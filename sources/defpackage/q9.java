package defpackage;

import android.view.View;
import android.widget.AdapterView;
import androidx.appcompat.widget.SearchView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q9 implements AdapterView.OnItemClickListener {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ q9(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // android.widget.AdapterView.OnItemClickListener
    public final void onItemClick(AdapterView adapterView, View view, int i, long j) {
        Object item;
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 0:
                s9 s9Var = (s9) obj;
                v9 v9Var = s9Var.H;
                v9Var.setSelection(i);
                if (v9Var.getOnItemClickListener() != null) {
                    v9Var.performItemClick(view, i, s9Var.E.getItemId(i));
                }
                s9Var.dismiss();
                break;
            case 1:
                dw0 dw0Var = (dw0) obj;
                bt0 bt0Var = dw0Var.e;
                if (i < 0) {
                    item = !bt0Var.z.isShowing() ? null : bt0Var.c.getSelectedItem();
                } else {
                    item = dw0Var.getAdapter().getItem(i);
                }
                int i2 = dw0.m;
                dw0Var.c(item);
                AdapterView.OnItemClickListener onItemClickListener = dw0Var.getOnItemClickListener();
                if (onItemClickListener != null) {
                    if (view == null || i < 0) {
                        view = !bt0Var.z.isShowing() ? null : bt0Var.c.getSelectedView();
                        i = !bt0Var.z.isShowing() ? -1 : bt0Var.c.getSelectedItemPosition();
                        j = !bt0Var.z.isShowing() ? Long.MIN_VALUE : bt0Var.c.getSelectedItemId();
                    }
                    onItemClickListener.onItemClick(bt0Var.c, view, i, j);
                }
                bt0Var.dismiss();
                break;
            default:
                ((SearchView) obj).onItemClicked(i, 0, null);
                break;
        }
    }
}
