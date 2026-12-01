package defpackage;

import android.animation.Animator;
import com.google.android.material.floatingactionbutton.ExtendedFloatingActionButton;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class v70 extends qe {
    public final /* synthetic */ ExtendedFloatingActionButton g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public v70(ExtendedFloatingActionButton extendedFloatingActionButton, gv0 gv0Var) {
        super(extendedFloatingActionButton, gv0Var);
        this.g = extendedFloatingActionButton;
    }

    @Override // defpackage.qe
    public final int c() {
        return gf1.mtrl_extended_fab_show_motion_spec;
    }

    @Override // defpackage.qe
    public final void e() {
        this.d.b = null;
        this.g.a = (byte) 0;
    }

    @Override // defpackage.qe
    public final void f(Animator animator) {
        gv0 gv0Var = this.d;
        Animator animator2 = (Animator) gv0Var.b;
        if (animator2 != null) {
            animator2.cancel();
        }
        gv0Var.b = animator;
        ExtendedFloatingActionButton extendedFloatingActionButton = this.g;
        extendedFloatingActionButton.setVisibility(0);
        extendedFloatingActionButton.a = (byte) 2;
    }

    @Override // defpackage.qe
    public final void g() {
        ExtendedFloatingActionButton extendedFloatingActionButton = this.g;
        extendedFloatingActionButton.setVisibility(0);
        extendedFloatingActionButton.setAlpha(1.0f);
        extendedFloatingActionButton.setScaleY(1.0f);
        extendedFloatingActionButton.setScaleX(1.0f);
    }

    @Override // defpackage.qe
    public final boolean h() {
        int i = ExtendedFloatingActionButton.o;
        ExtendedFloatingActionButton extendedFloatingActionButton = this.g;
        int visibility = extendedFloatingActionButton.getVisibility();
        byte b = extendedFloatingActionButton.a;
        if (visibility != 0) {
            if (b != 2) {
                return false;
            }
        } else if (b == 1) {
            return false;
        }
        return true;
    }
}
