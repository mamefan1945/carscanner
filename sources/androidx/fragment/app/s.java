package androidx.fragment.app;

import android.view.View;
import android.view.ViewGroup;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s implements View.OnAttachStateChangeListener {
    public final /* synthetic */ b0 a;
    public final /* synthetic */ t b;

    public s(t tVar, b0 b0Var) {
        this.b = tVar;
        this.a = b0Var;
    }

    @Override // android.view.View.OnAttachStateChangeListener
    public final void onViewAttachedToWindow(View view) {
        b0 b0Var = this.a;
        Fragment fragment = b0Var.c;
        b0Var.k();
        g0.i((ViewGroup) fragment.mView.getParent(), this.b.a).h();
    }

    @Override // android.view.View.OnAttachStateChangeListener
    public final void onViewDetachedFromWindow(View view) {
    }
}
