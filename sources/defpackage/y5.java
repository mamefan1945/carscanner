package defpackage;

import android.content.DialogInterface;
import android.view.View;
import android.widget.AdapterView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class y5 implements AdapterView.OnItemClickListener {
    public final /* synthetic */ e6 a;
    public final /* synthetic */ b6 b;

    public y5(b6 b6Var, e6 e6Var) {
        this.b = b6Var;
        this.a = e6Var;
    }

    @Override // android.widget.AdapterView.OnItemClickListener
    public final void onItemClick(AdapterView adapterView, View view, int i, long j) {
        b6 b6Var = this.b;
        DialogInterface.OnClickListener onClickListener = b6Var.mOnClickListener;
        e6 e6Var = this.a;
        onClickListener.onClick(e6Var.b, i);
        if (b6Var.mIsSingleChoice) {
            return;
        }
        e6Var.b.dismiss();
    }
}
