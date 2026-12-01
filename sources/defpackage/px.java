package defpackage;

import androidx.fragment.app.Fragment;
import androidx.fragment.app.f;
import androidx.fragment.app.f0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class px extends f {
    public final Object b;
    public final boolean c;
    public final Object d;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public px(f0 f0Var, boolean z, boolean z2) {
        super(f0Var);
        Fragment fragment = f0Var.c;
        ww1 ww1Var = f0Var.a;
        ww1 ww1Var2 = ww1.VISIBLE;
        this.b = ww1Var == ww1Var2 ? z ? fragment.getReenterTransition() : fragment.getEnterTransition() : z ? fragment.getReturnTransition() : fragment.getExitTransition();
        this.c = f0Var.a == ww1Var2 ? z ? fragment.getAllowReturnTransitionOverlap() : fragment.getAllowEnterTransitionOverlap() : true;
        this.d = z2 ? z ? fragment.getSharedElementReturnTransition() : fragment.getSharedElementEnterTransition() : null;
    }

    public final de0 b() {
        Object obj = this.b;
        de0 de0VarC = c(obj);
        Object obj2 = this.d;
        de0 de0VarC2 = c(obj2);
        if (de0VarC == null || de0VarC2 == null || de0VarC == de0VarC2) {
            return de0VarC == null ? de0VarC2 : de0VarC;
        }
        t31.e("Mixing framework transitions and AndroidX transitions is not allowed. Fragment ", this.a.c, " returned Transition ", obj, " which uses a different Transition  type than its shared element transition ", obj2);
        return null;
    }

    public final de0 c(Object obj) {
        if (obj == null) {
            return null;
        }
        de0 de0Var = wd0.PLATFORM_IMPL;
        if (de0Var != null && de0Var.canHandle(obj)) {
            return de0Var;
        }
        de0 de0Var2 = wd0.SUPPORT_IMPL;
        if (de0Var2 != null && de0Var2.canHandle(obj)) {
            return de0Var2;
        }
        StringBuilder sb = new StringBuilder("Transition ");
        sb.append(obj);
        Fragment fragment = this.a.c;
        sb.append(" for fragment ");
        sb.append(fragment);
        sb.append(" is not a valid framework Transition or AndroidX Transition");
        throw new IllegalArgumentException(sb.toString());
    }
}
