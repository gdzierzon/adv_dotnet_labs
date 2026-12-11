using System.Reflection;
using AttributesLib;

namespace MainApp;

public partial class Form1 : Form
{
    // Maps each form's [FormDescription] text to its discovered System.Type
    private readonly Dictionary<string, Type> _formTypes = new();

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        string configuredPath = Properties.Settings.Default.LibraryPath;
        string path = Path.IsPathRooted(configuredPath)
            ? configuredPath
            : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, configuredPath));

        if (!File.Exists(path))
        {
            MessageBox.Show(
                $"Could not find HumanResourcesLib.dll at:\n{path}\n\nBuild Ex01 (AttributesLib) and Ex02 (HumanResourcesLib) first.",
                "Plugin Assembly Not Found",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        Assembly asm = Assembly.LoadFrom(path);

        foreach (Type ty in asm.GetTypes())
        {
            if (ty.IsSubclassOf(typeof(Form)) && !ty.IsAbstract)
            {
                FormDescriptionAttribute? attr = ty.GetCustomAttribute<FormDescriptionAttribute>();
                if (attr is null)
                {
                    continue;
                }

                listBox1.Items.Add(attr.Description);
                _formTypes[attr.Description] = ty;
            }
        }
    }

    private void button1_Click(object? sender, EventArgs e)
    {
        if (listBox1.SelectedItem is string descriptiveName &&
            _formTypes.TryGetValue(descriptiveName, out Type? formType) &&
            Activator.CreateInstance(formType) is Form theForm)
        {
            theForm.ShowDialog();
        }
    }
}
