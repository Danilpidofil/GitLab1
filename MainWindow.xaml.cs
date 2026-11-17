using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using GitLab1.Models;
using GitLab1.Services;
using Microsoft.Win32;

namespace GitLab1
{
    public partial class MainWindow : Window
    {
        private readonly EnemyTemplateList enemyList = new EnemyTemplateList();
        private readonly ObservableCollection<EnemyIcon> icons = new ObservableCollection<EnemyIcon>();

        public MainWindow()
        {
            InitializeComponent();
            lstEnemies.ItemsSource = enemyList.Observable;
            lstIcons.ItemsSource = icons;
        }

        // ---------- Загрузка иконок ----------
        private void BtnLoadIcons_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "PNG images (*.png)|*.png",
                Multiselect = true,
                Title = "Выберите .png иконки"
            };
            if (dlg.ShowDialog() != true) return;

            icons.Clear();
            foreach (var file in dlg.FileNames)
            {
                try
                {
                    var bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.UriSource = new Uri(file);
                    bmp.EndInit();
                    bmp.Freeze();

                    icons.Add(new EnemyIcon(file));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось загрузить {file}: {ex.Message}");
                }
            }
        }

        private void LstIcons_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // выбор иконки — запоминаем, действия при добавлении
        }

        // ---------- CRUD ----------
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите имя противника.");
                return;
            }

            var enemy = new EnemyTemplate
            {
                Name = txtName.Text.Trim(),
                BaseHealth = ParseInt(txtBaseHealth.Text, 100),
                HealthModifier = ParseDouble(txtHealthMod.Text, 1.0),
                BaseGold = ParseInt(txtBaseGold.Text, 10),
                GoldModifier = ParseDouble(txtGoldMod.Text, 1.0),
                SpawnChance = ParseDouble(txtSpawnChance.Text, 0.5)
            };

            if (lstIcons.SelectedItem is EnemyIcon icon)
                enemy.SetIcon(icon);

            enemyList.Add(enemy);
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (lstEnemies.SelectedItem is EnemyTemplate enemy)
            {
                enemy.Name = txtName.Text.Trim();
                enemy.BaseHealth = ParseInt(txtBaseHealth.Text, enemy.BaseHealth);
                enemy.HealthModifier = ParseDouble(txtHealthMod.Text, enemy.HealthModifier);
                enemy.BaseGold = ParseInt(txtBaseGold.Text, enemy.BaseGold);
                enemy.GoldModifier = ParseDouble(txtGoldMod.Text, enemy.GoldModifier);
                enemy.SpawnChance = ParseDouble(txtSpawnChance.Text, enemy.SpawnChance);

                if (lstIcons.SelectedItem is EnemyIcon icon)
                    enemy.SetIcon(icon);

                lstEnemies.Items.Refresh();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (lstEnemies.SelectedItem is EnemyTemplate enemy)
                enemyList.Remove(enemy);
        }

        // ---------- Выбор противника ----------
        private void LstEnemies_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstEnemies.SelectedItem is EnemyTemplate enemy)
            {
                txtName.Text = enemy.Name;
                txtBaseHealth.Text = enemy.BaseHealth.ToString();
                txtHealthMod.Text = enemy.HealthModifier.ToString("0.##");
                txtBaseGold.Text = enemy.BaseGold.ToString();
                txtGoldMod.Text = enemy.GoldModifier.ToString("0.##");
                txtSpawnChance.Text = enemy.SpawnChance.ToString("0.##");

                imgEnemyIcon.Source = null;
                if (!string.IsNullOrEmpty(enemy.IconFullPath) && File.Exists(enemy.IconFullPath))
                {
                    try
                    {
                        var bmp = new BitmapImage();
                        bmp.BeginInit();
                        bmp.CacheOption = BitmapCacheOption.OnLoad;
                        bmp.UriSource = new Uri(enemy.IconFullPath);
                        bmp.EndInit();
                        bmp.Freeze();
                        imgEnemyIcon.Source = bmp;
                    }
                    catch { }
                }
            }
        }

        // ---------- Сохранение / загрузка ----------
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog { Filter = "JSON (*.json)|*.json", FileName = "enemies.json" };
            if (dlg.ShowDialog() == true)
            {
                enemyList.SaveToJson(dlg.FileName);
                MessageBox.Show("Сохранено.");
            }
        }

        private void BtnLoad_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "JSON (*.json)|*.json" };
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    enemyList.LoadFromJson(dlg.FileName);
                    MessageBox.Show("Загружено.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки: " + ex.Message);
                }
            }
        }

        // ---------- Утилиты ----------
        private static int ParseInt(string s, int fallback) =>
            int.TryParse(s, out var v) ? v : fallback;

        private static double ParseDouble(string s, double fallback) =>
            double.TryParse(s, out var v) ? v : fallback;
    }
}