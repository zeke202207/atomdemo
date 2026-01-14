using AtomUI.Desktop.Controls;
using ReactiveUI;
using ReactiveUI.SourceGenerators;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace AvaloniaApplication2;

public partial class TestViewModel : ReactiveObject
{
    public ICommand OpenCommand { get; }

    [Reactive]
    private ObservableCollection<TreeViewItemData> _deptItems = new();
    [Reactive]
    private TreeViewItemData _selectedDept;

    [Reactive]
    private ObservableCollection<ISelectOption> _roles = new();
    [Reactive]
    private IList<ISelectOption> _selectedRole = new List<ISelectOption>();

    public TestViewModel()
    {
        OpenCommand = ReactiveCommand.Create(() => Open());

        DeptItems.Add(new TreeViewItemData()
        {
            Header = "parent 1",
            Value = "parent 1",
            Children = [
                   new TreeViewItemData()
                    {
                        Header = "parent 1-0",
                        Value  = "parent 1-0",
                        Children = [
                            new TreeViewItemData()
                            {
                                Header = "leaf1",
                                Value  = "leaf1",
                            },
                            new TreeViewItemData()
                            {
                                Header = "leaf2",
                                Value  = "leaf2",
                            },
                            new TreeViewItemData()
                            {
                                Header = "leaf3",
                                Value  = "leaf3",
                            },
                            new TreeViewItemData()
                            {
                                Header = "leaf4",
                                Value  = "leaf4",
                            },
                            new TreeViewItemData()
                            {
                                Header = "leaf5",
                                Value  = "leaf5",
                            },
                            new TreeViewItemData()
                            {
                                Header = "leaf6",
                                Value  = "leaf6",
                            },
                        ]
                    },
                    new TreeViewItemData()
                    {
                        Header = "parent 1-1",
                        Value  = "parent 1-1",
                        Children = [
                            new TreeViewItemData()
                            {
                                Header = "leaf11",
                                Value  = "leaf11",
                            }
                        ]
                    }
               ]
        });

        Roles.Add(new SelectOption()
        {
            Group = "admin",
            Header = "zeke",
            Value = "0"
        });
        Roles.Add(new SelectOption()
        {
            Group = "admin",
            Header = "zeke1",
            Value = "1"
        });
        Roles.Add(new SelectOption()
        {
            Group = "user",
            Header = "zeke2",
            Value = "2"
        });
    }

    public void Open()
    {
        var treeNode = DeptItems.FirstOrDefault().Children![1].Children[0] as TreeViewItemData;
        SelectedDept = treeNode;

        ///设置选中下标1的角色
        SelectedRole.Add(Roles[1]);
    }
}
