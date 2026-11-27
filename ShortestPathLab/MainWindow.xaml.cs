
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ShortestPathLab
{
    public partial class MainWindow : Window
    {
        private readonly GraphAlgorithms graph = new();

        private readonly Point[] positions =
        {
            new(100, 70),
            new(350, 60),
            new(160, 240),
            new(420, 250),
            new(650, 110)
        };

        public MainWindow()
        {
            InitializeComponent();

            string[] names = { "A", "B", "C", "D", "E" };

            StartCombo.ItemsSource = names;
            EndCombo.ItemsSource = names;

            StartCombo.SelectedIndex = 0;
            EndCombo.SelectedIndex = 4;

            DrawGraph(Array.Empty<int>());
            ShowMatrix();
        }

        private void FindPath_Click(
            object sender, RoutedEventArgs e)
        {
            int start = StartCombo.SelectedIndex;
            int end = EndCombo.SelectedIndex;

            if (start < 0 || end < 0)
                return;

            var path = graph.GetPath(start, end);

            DrawGraph(path.ToArray());

            if (path.Count == 0)
            {
                ResultText.Text = "Путь не найден.";
                return;
            }

            string route = string.Join(" → ",
                path.Select(x => (char)('A' + x)));

            int distance = graph.Distances[start, end];

            ResultText.Text =
                $"Путь: {route} | Длина: {distance}";
        }

        private void DrawGraph(int[] path)
        {
            GraphCanvas.Children.Clear();

            for (int i = 0; i < GraphAlgorithms.N; i++)
            {
                for (int j = i + 1;
                     j < GraphAlgorithms.N; j++)
                {
                    int weight = graph.Weights[i, j];

                    if (weight == GraphAlgorithms.INF)
                        continue;

                    bool selected = false;

                    for (int k = 0; k < path.Length - 1; k++)
                    {
                        if ((path[k] == i && path[k + 1] == j) ||
                            (path[k] == j && path[k + 1] == i))
                        {
                            selected = true;
                            break;
                        }
                    }

                    var line = new Line
                    {
                        X1 = positions[i].X,
                        Y1 = positions[i].Y,
                        X2 = positions[j].X,
                        Y2 = positions[j].Y,
                        Stroke = selected
                            ? Brushes.OrangeRed
                            : Brushes.SlateGray,
                        StrokeThickness = selected ? 5 : 2
                    };

                    GraphCanvas.Children.Add(line);

                    var label = new TextBlock
                    {
                        Text = weight.ToString(),
                        FontSize = 15,
                        FontWeight = FontWeights.Bold,
                        Background = Brushes.White
                    };

                    Canvas.SetLeft(label,
                        (positions[i].X + positions[j].X) / 2);
                    Canvas.SetTop(label,
                        (positions[i].Y + positions[j].Y) / 2);

                    GraphCanvas.Children.Add(label);
                }
            }

            for (int i = 0; i < GraphAlgorithms.N; i++)
            {
                bool onPath = path.Contains(i);

                var circle = new Ellipse
                {
                    Width = 44,
                    Height = 44,
                    Fill = onPath
                        ? Brushes.OrangeRed
                        : Brushes.MediumSlateBlue
                };

                Canvas.SetLeft(circle, positions[i].X - 22);
                Canvas.SetTop(circle, positions[i].Y - 22);
                GraphCanvas.Children.Add(circle);

                var name = new TextBlock
                {
                    Text = ((char)('A' + i)).ToString(),
                    FontSize = 17,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.White
                };

                Canvas.SetLeft(name, positions[i].X - 6);
                Canvas.SetTop(name, positions[i].Y - 12);
                GraphCanvas.Children.Add(name);
            }
        }

        private void ShowMatrix()
        {
            string result = "      A    B    C    D    E\n";

            for (int i = 0; i < GraphAlgorithms.N; i++)
            {
                result += $"{(char)('A' + i)}  ";

                for (int j = 0; j < GraphAlgorithms.N; j++)
                {
                    int value = graph.Distances[i, j];

                    result += value == GraphAlgorithms.INF
                        ? "    ∞"
                        : $"{value,5}";
                }

                result += "\n";
            }

            MatrixText.Text = result;
        }
    }
}
