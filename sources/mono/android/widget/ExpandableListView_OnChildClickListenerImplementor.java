package mono.android.widget;

import android.view.View;
import android.widget.ExpandableListView;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ExpandableListView_OnChildClickListenerImplementor implements IGCUserPeer, ExpandableListView.OnChildClickListener {
    public static final String __md_methods = "n_onChildClick:(Landroid/widget/ExpandableListView;Landroid/view/View;IIJ)Z:GetOnChildClick_Landroid_widget_ExpandableListView_Landroid_view_View_IIJHandler:Android.Widget.ExpandableListView+IOnChildClickListenerInvoker, Mono.Android, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Widget.ExpandableListView+IOnChildClickListenerImplementor, Mono.Android", ExpandableListView_OnChildClickListenerImplementor.class, __md_methods);
    }

    public ExpandableListView_OnChildClickListenerImplementor() {
        if (getClass() == ExpandableListView_OnChildClickListenerImplementor.class) {
            TypeManager.Activate("Android.Widget.ExpandableListView+IOnChildClickListenerImplementor, Mono.Android", "", this, new Object[0]);
        }
    }

    private native boolean n_onChildClick(ExpandableListView expandableListView, View view, int i, int i2, long j);

    @Override // mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    @Override // android.widget.ExpandableListView.OnChildClickListener
    public boolean onChildClick(ExpandableListView expandableListView, View view, int i, int i2, long j) {
        return n_onChildClick(expandableListView, view, i, i2, j);
    }
}
