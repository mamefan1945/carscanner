package androidx.fragment.app;

import android.content.Context;
import android.util.Log;
import android.view.View;
import android.view.ViewGroup;
import android.view.animation.Animation;
import defpackage.ix;
import defpackage.mc0;
import defpackage.my1;
import defpackage.nc0;
import defpackage.sw1;
import defpackage.ww1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c extends sw1 {
    public final d c;

    public c(d dVar) {
        this.c = dVar;
    }

    @Override // defpackage.sw1
    public final void b(ViewGroup viewGroup) {
        viewGroup.getClass();
        f0 f0Var = this.c.a;
        View view = f0Var.c.mView;
        view.clearAnimation();
        viewGroup.endViewTransition(view);
        f0Var.c(this);
        if (FragmentManager.isLoggingEnabled(2)) {
            Log.v(FragmentManager.TAG, "Animation from operation " + f0Var + " has been cancelled.");
        }
    }

    @Override // defpackage.sw1
    public final void c(ViewGroup viewGroup) {
        viewGroup.getClass();
        d dVar = this.c;
        f0 f0Var = dVar.a;
        if (dVar.a()) {
            f0Var.c(this);
            return;
        }
        Context context = viewGroup.getContext();
        View view = f0Var.c.mView;
        context.getClass();
        mc0 mc0VarB = dVar.b(context);
        if (mc0VarB == null) {
            my1.k("Required value was null.");
            return;
        }
        Animation animation = mc0VarB.animation;
        if (animation == null) {
            my1.k("Required value was null.");
            return;
        }
        if (f0Var.a != ww1.REMOVED) {
            view.startAnimation(animation);
            f0Var.c(this);
            return;
        }
        viewGroup.startViewTransition(view);
        nc0 nc0Var = new nc0(animation, viewGroup, view);
        nc0Var.setAnimationListener(new ix(f0Var, viewGroup, view, this));
        view.startAnimation(nc0Var);
        if (FragmentManager.isLoggingEnabled(2)) {
            Log.v(FragmentManager.TAG, "Animation from operation " + f0Var + " has started.");
        }
    }
}
