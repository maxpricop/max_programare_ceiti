using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace Lectia8;

public partial class MainWindow : Window {
    private double a;
    private double b;
    private double c;

    public MainWindow() {
        InitializeComponent();
        DegreeComboBox.SelectionChanged += DegreeComboBox_SelectionChanged;
        Draw();
    }

    private void DrawButton_Click(object? sender, RoutedEventArgs e) {
        Draw();
    }

    private void ClearButton_Click(object? sender, RoutedEventArgs e) {
        ClearGraph();
    }

    private void ClearGraph() {
        CurveCanvas.Children.Clear();
        FormulaText.Text = "";
        RootsText.Text = "";
        VertexText.Text = "";
        ErrorText.IsVisible = false;
    }

    private void DegreeComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e) {
        CPanel.IsVisible = DegreeComboBox.SelectedIndex == 1;
        Draw();
    }

    private static bool ReadNumber(TextBox input, out double value) {
        return double.TryParse(input.Text, out value)
            && double.IsFinite(value) && Math.Abs(value) <= 1_000_000;
    }

    private void Draw() {
        bool quadratic = DegreeComboBox.SelectedIndex == 1;
        double newC = 0;
        if (!ReadNumber(ATextBox, out double newA)
            || !ReadNumber(BTextBox, out double newB)
            || (quadratic && !ReadNumber(CTextBox, out newC))) {
            ClearGraph();
            ErrorText.Text = "Coeficienții trebuie să fie numere între -1 000 000 și 1 000 000.";
            ErrorText.IsVisible = true;
            return;
        }

        // Pentru a * x + b, coeficientul lui x^2 este zero.
        a = quadratic ? newA : 0;
        b = quadratic ? newB : newA;
        c = quadratic ? newC : newB;
        ErrorText.IsVisible = false;

        string formula = AddTerm("", a, "x²");
        formula = AddTerm(formula, b, "x");
        formula = AddTerm(formula, c, "");
        FormulaText.Text = "f(x) = " + (formula == "" ? "0" : formula);

        ShowResults();
        DrawAxes();
        DrawCurve();
    }

    private static string Number(double value) {
        if (value == 0) {
            return "0";
        }
        if (!double.IsFinite(value)) {
            return "în afara limitelor de calcul";
        }
        if (Math.Abs(value) < 0.0001 || Math.Abs(value) >= 10_000_000) {
            return value.ToString("G5");
        }
        return value.ToString("0.####");
    }

    private static string AddTerm(string formula, double coefficient, string variable) {
        if (coefficient == 0) {
            return formula;
        }
        string sign = coefficient < 0 ? "-" : "+";
        string number = Math.Abs(coefficient) == 1 && variable != "" ? "" : Number(Math.Abs(coefficient));
        string prefix = formula == "" ? (coefficient < 0 ? "-" : "") : $" {sign} ";
        return formula + prefix + number + variable;
    }

    private void ShowResults() {
        VertexText.Text = "";
        if (a == 0) {
            if (b != 0) {
                RootsText.Text = $"x = {Number(-c / b)}";
            } else {
                RootsText.Text = c == 0 ? "Orice număr real este soluție." : "Ecuația nu are soluții.";
            }
            return;
        }

        double delta = b * b - 4 * a * c;
        // Ignorăm diferențele foarte mici produse de rotunjirea numerelor zecimale.
        if (Math.Abs(delta) <= 1e-12 * (b * b + Math.Abs(4 * a * c))) {
            delta = 0;
        }
        double vertexX = -b / (2 * a);
        double vertexY = -delta / (4 * a);
        string direction = a > 0 ? "în sus" : "în jos";
        VertexText.Text = $"Vârful V({Number(vertexX)}; {Number(vertexY)}). Deschidere {direction}.";

        if (delta < 0) {
            RootsText.Text = $"Δ = {Number(delta)}. Ecuația nu are soluții reale.";
        } else if (delta == 0) {
            RootsText.Text = $"Δ = 0. Soluție dublă: x = {Number(vertexX)}";
        } else {
            double squareRoot = Math.Sqrt(delta);
            // Calculăm a doua rădăcină din produsul x1 * x2 = c / a, pentru precizie.
            double q = -0.5 * (b + (b >= 0 ? squareRoot : -squareRoot));
            double x1 = q / a;
            double x2 = c / q;
            RootsText.Text = $"Δ = {Number(delta)}. x₁ = {Number(Math.Min(x1, x2))}; x₂ = {Number(Math.Max(x1, x2))}";
        }
    }

    private void DrawAxes() {
        AxesCanvas.Children.Clear();
        IBrush grid = Brush.Parse("#E4E4E4");
        IBrush axis = Brush.Parse("#303030");

        for (int i = -14; i <= 14; i++) {
            double x = 450 + i * 30;
            AddLine(x, 30, x, 450, grid);
            AddLine(x, 237, x, 243, axis);
            if (i != 0 && i % 2 == 0) {
                AddLabel(i.ToString(), x - 18, 249, 36);
            }
        }

        for (int i = -7; i <= 7; i++) {
            double y = 240 - i * 30;
            AddLine(30, y, 870, y, grid);
            AddLine(447, y, 453, y, axis);
            if (i != 0 && i % 2 == 0) {
                AddLabel(i.ToString(), 398, y - 8, 44);
            }
        }

        AddLine(30, 240, 882, 240, axis, 1.5);
        AddLine(450, 450, 450, 18, axis, 1.5);
        AddLine(882, 240, 876, 236, axis, 1.5);
        AddLine(882, 240, 876, 244, axis, 1.5);
        AddLine(450, 18, 446, 24, axis, 1.5);
        AddLine(450, 18, 454, 24, axis, 1.5);
        AddLabel("0", 428, 249, 18);
        AddLabel("x", 881, 249, 18);
        AddLabel("y", 460, 9, 18);
    }

    private void AddLine(double x1, double y1, double x2, double y2, IBrush color, double thickness = 1) {
        AxesCanvas.Children.Add(new Line {
            StartPoint = new Point(x1, y1),
            EndPoint = new Point(x2, y2),
            Stroke = color,
            StrokeThickness = thickness
        });
    }

    private void AddLabel(string text, double left, double top, double width) {
        TextBlock label = new() {
            Text = text,
            FontSize = 12,
            Foreground = Brush.Parse("#303030"),
            Width = width,
            TextAlignment = TextAlignment.Center
        };
        Canvas.SetLeft(label, left);
        Canvas.SetTop(label, top);
        AxesCanvas.Children.Add(label);
    }

    private void DrawCurve() {
        CurveCanvas.Children.Clear();
        Polyline curve = new() {
            Stroke = Brush.Parse("#004899"),
            StrokeThickness = 2,
            StrokeJoin = PenLineJoin.Round,
            Points = []
        };
        curve.Classes.Add("function");

        for (int pixel = 0; pixel <= 840; pixel++) {
            // Centrul este originea, iar axa Oy a ecranului este orientată în jos.
            double x = (pixel - 420) / 30.0;
            double y = a * x * x + b * x + c;
            curve.Points.Add(new Point(pixel, 210 - y * 30));
        }
        CurveCanvas.Children.Add(curve);
    }
}
