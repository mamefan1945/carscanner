package androidx.transition;

import android.os.Build;
import android.util.Log;
import android.view.View;
import defpackage.ag0;
import defpackage.bg0;
import defpackage.cg0;
import defpackage.mg1;
import defpackage.my1;
import defpackage.zf0;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e extends TransitionListenerAdapter {
    public View a;
    public zf0 b;

    @Override // androidx.transition.TransitionListenerAdapter, androidx.transition.Transition.TransitionListener
    public final void onTransitionEnd(Transition transition) {
        transition.removeListener(this);
        View view = this.a;
        if (Build.VERSION.SDK_INT == 28) {
            if (!bg0.g) {
                try {
                    bg0.b();
                    Method declaredMethod = bg0.b.getDeclaredMethod("removeGhost", View.class);
                    bg0.f = declaredMethod;
                    declaredMethod.setAccessible(true);
                } catch (NoSuchMethodException e) {
                    Log.i("GhostViewApi21", "Failed to retrieve removeGhost method", e);
                }
                bg0.g = true;
            }
            Method method = bg0.f;
            if (method != null) {
                try {
                    method.invoke(null, view);
                } catch (IllegalAccessException unused) {
                } catch (InvocationTargetException e2) {
                    my1.m(e2.getCause());
                    return;
                }
            }
        } else {
            int i = cg0.g;
            cg0 cg0Var = (cg0) view.getTag(mg1.ghost_view);
            if (cg0Var != null) {
                int i2 = cg0Var.d - 1;
                cg0Var.d = i2;
                if (i2 <= 0) {
                    ((ag0) cg0Var.getParent()).removeView(cg0Var);
                }
            }
        }
        view.setTag(mg1.transition_transform, null);
        view.setTag(mg1.parent_matrix, null);
    }

    @Override // androidx.transition.TransitionListenerAdapter, androidx.transition.Transition.TransitionListener
    public final void onTransitionPause(Transition transition) {
        this.b.setVisibility(4);
    }

    @Override // androidx.transition.TransitionListenerAdapter, androidx.transition.Transition.TransitionListener
    public final void onTransitionResume(Transition transition) {
        this.b.setVisibility(0);
    }
}
