package defpackage;

import android.widget.AbsListView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zs0 implements AbsListView.OnScrollListener {
    public final /* synthetic */ bt0 a;

    public zs0(bt0 bt0Var) {
        this.a = bt0Var;
    }

    @Override // android.widget.AbsListView.OnScrollListener
    public final void onScrollStateChanged(AbsListView absListView, int i) {
        bt0 bt0Var = this.a;
        xs0 xs0Var = bt0Var.r;
        f9 f9Var = bt0Var.z;
        if (i != 1 || f9Var.getInputMethodMode() == 2 || f9Var.getContentView() == null) {
            return;
        }
        bt0Var.v.removeCallbacks(xs0Var);
        xs0Var.run();
    }

    @Override // android.widget.AbsListView.OnScrollListener
    public final void onScroll(AbsListView absListView, int i, int i2, int i3) {
    }
}
