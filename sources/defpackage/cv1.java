package defpackage;

import android.app.Activity;
import android.os.IBinder;
import android.view.View;
import java.lang.ref.WeakReference;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cv1 implements View.OnAttachStateChangeListener {
    public final dv1 a;
    public final WeakReference b;

    public cv1(dv1 dv1Var, Activity activity) {
        dv1Var.getClass();
        this.a = dv1Var;
        this.b = new WeakReference(activity);
    }

    @Override // android.view.View.OnAttachStateChangeListener
    public final void onViewAttachedToWindow(View view) {
        view.getClass();
        view.removeOnAttachStateChangeListener(this);
        Activity activity = (Activity) this.b.get();
        dv1.Companion.getClass();
        IBinder iBinderA = bv1.a(activity);
        if (activity == null || iBinderA == null) {
            return;
        }
        this.a.c(iBinderA, activity);
    }

    @Override // android.view.View.OnAttachStateChangeListener
    public final void onViewDetachedFromWindow(View view) {
        view.getClass();
    }
}
