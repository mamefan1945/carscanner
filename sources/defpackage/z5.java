package defpackage;

import android.view.View;
import android.widget.AdapterView;
import androidx.appcompat.app.AlertController$RecycleListView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class z5 implements AdapterView.OnItemClickListener {
    public final /* synthetic */ AlertController$RecycleListView a;
    public final /* synthetic */ e6 b;
    public final /* synthetic */ b6 c;

    public z5(b6 b6Var, AlertController$RecycleListView alertController$RecycleListView, e6 e6Var) {
        this.c = b6Var;
        this.a = alertController$RecycleListView;
        this.b = e6Var;
    }

    @Override // android.widget.AdapterView.OnItemClickListener
    public final void onItemClick(AdapterView adapterView, View view, int i, long j) {
        b6 b6Var = this.c;
        boolean[] zArr = b6Var.mCheckedItems;
        AlertController$RecycleListView alertController$RecycleListView = this.a;
        if (zArr != null) {
            zArr[i] = alertController$RecycleListView.isItemChecked(i);
        }
        b6Var.mOnCheckboxClickListener.onClick(this.b.b, i, alertController$RecycleListView.isItemChecked(i));
    }
}
