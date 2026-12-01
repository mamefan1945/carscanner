package defpackage;

import android.animation.Animator;
import com.google.android.material.floatingactionbutton.ExtendedFloatingActionButton;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u70 extends qe {
    public boolean g;
    public final /* synthetic */ ExtendedFloatingActionButton h;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public u70(ExtendedFloatingActionButton extendedFloatingActionButton, gv0 gv0Var) {
        super(extendedFloatingActionButton, gv0Var);
        this.h = extendedFloatingActionButton;
    }

    @Override // defpackage.qe
    public final void d() {
        super.d();
        this.g = true;
    }

    @Override // defpackage.qe
    public final void e() {
        this.d.b = null;
        ExtendedFloatingActionButton extendedFloatingActionButton = this.h;
        extendedFloatingActionButton.a = (byte) 0;
        if (this.g) {
            return;
        }
        extendedFloatingActionButton.setVisibility(8);
    }

    @Override // defpackage.qe
    public final void f(Animator animator) {
        gv0 gv0Var = this.d;
        Animator animator2 = (Animator) gv0Var.b;
        if (animator2 != null) {
            animator2.cancel();
        }
        gv0Var.b = animator;
        this.g = false;
        ExtendedFloatingActionButton extendedFloatingActionButton = this.h;
        extendedFloatingActionButton.setVisibility(0);
        extendedFloatingActionButton.a = (byte) 1;
    }

    @Override // defpackage.qe
    public final void g() {
        this.h.setVisibility(8);
    }

    @Override // defpackage.qe
    public final boolean h() {
        int i = ExtendedFloatingActionButton.o;
        ExtendedFloatingActionButton extendedFloatingActionButton = this.h;
        int visibility = extendedFloatingActionButton.getVisibility();
        byte b = extendedFloatingActionButton.a;
        if (visibility == 0) {
            if (b != 1) {
                return false;
            }
        } else if (b == 2) {
            return false;
        }
        return true;
    }
}
