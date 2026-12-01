package defpackage;

import android.animation.Animator;
import android.animation.AnimatorSet;
import android.animation.PropertyValuesHolder;
import android.text.TextUtils;
import android.view.ViewGroup;
import androidx.core.view.ViewCompat;
import com.google.android.material.floatingactionbutton.ExtendedFloatingActionButton;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t70 extends qe {
    public final w70 g;
    public final boolean h;
    public final /* synthetic */ ExtendedFloatingActionButton i;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public t70(ExtendedFloatingActionButton extendedFloatingActionButton, gv0 gv0Var, w70 w70Var, boolean z) {
        super(extendedFloatingActionButton, gv0Var);
        this.i = extendedFloatingActionButton;
        this.g = w70Var;
        this.h = z;
    }

    @Override // defpackage.qe
    public final AnimatorSet a() {
        x11 x11VarB = this.f;
        if (x11VarB == null) {
            x11VarB = this.e;
            if (x11VarB == null) {
                x11VarB = x11.b(this.a, c());
                this.e = x11VarB;
            }
            x11VarB.getClass();
        }
        boolean zG = x11VarB.g("width");
        w70 w70Var = this.g;
        ExtendedFloatingActionButton extendedFloatingActionButton = this.i;
        if (zG) {
            PropertyValuesHolder[] propertyValuesHolderArrE = x11VarB.e("width");
            propertyValuesHolderArrE[0].setFloatValues(extendedFloatingActionButton.getWidth(), w70Var.g());
            x11VarB.h("width", propertyValuesHolderArrE);
        }
        if (x11VarB.g("height")) {
            PropertyValuesHolder[] propertyValuesHolderArrE2 = x11VarB.e("height");
            propertyValuesHolderArrE2[0].setFloatValues(extendedFloatingActionButton.getHeight(), w70Var.getHeight());
            x11VarB.h("height", propertyValuesHolderArrE2);
        }
        if (x11VarB.g("paddingStart")) {
            PropertyValuesHolder[] propertyValuesHolderArrE3 = x11VarB.e("paddingStart");
            propertyValuesHolderArrE3[0].setFloatValues(ViewCompat.getPaddingStart(extendedFloatingActionButton), w70Var.j());
            x11VarB.h("paddingStart", propertyValuesHolderArrE3);
        }
        if (x11VarB.g("paddingEnd")) {
            PropertyValuesHolder[] propertyValuesHolderArrE4 = x11VarB.e("paddingEnd");
            propertyValuesHolderArrE4[0].setFloatValues(ViewCompat.getPaddingEnd(extendedFloatingActionButton), w70Var.d());
            x11VarB.h("paddingEnd", propertyValuesHolderArrE4);
        }
        if (x11VarB.g("labelOpacity")) {
            PropertyValuesHolder[] propertyValuesHolderArrE5 = x11VarB.e("labelOpacity");
            boolean z = this.h;
            propertyValuesHolderArrE5[0].setFloatValues(z ? 0.0f : 1.0f, z ? 1.0f : 0.0f);
            x11VarB.h("labelOpacity", propertyValuesHolderArrE5);
        }
        return b(x11VarB);
    }

    @Override // defpackage.qe
    public final int c() {
        return this.h ? gf1.mtrl_extended_fab_change_size_expand_motion_spec : gf1.mtrl_extended_fab_change_size_collapse_motion_spec;
    }

    @Override // defpackage.qe
    public final void e() {
        this.d.b = null;
        ExtendedFloatingActionButton extendedFloatingActionButton = this.i;
        extendedFloatingActionButton.k = false;
        extendedFloatingActionButton.setHorizontallyScrolling(false);
        ViewGroup.LayoutParams layoutParams = extendedFloatingActionButton.getLayoutParams();
        if (layoutParams == null) {
            return;
        }
        w70 w70Var = this.g;
        layoutParams.width = w70Var.h().width;
        layoutParams.height = w70Var.h().height;
    }

    @Override // defpackage.qe
    public final void f(Animator animator) {
        gv0 gv0Var = this.d;
        Animator animator2 = (Animator) gv0Var.b;
        if (animator2 != null) {
            animator2.cancel();
        }
        gv0Var.b = animator;
        boolean z = this.h;
        ExtendedFloatingActionButton extendedFloatingActionButton = this.i;
        extendedFloatingActionButton.j = z;
        extendedFloatingActionButton.k = true;
        extendedFloatingActionButton.setHorizontallyScrolling(true);
    }

    @Override // defpackage.qe
    public final void g() {
        ExtendedFloatingActionButton extendedFloatingActionButton = this.i;
        boolean z = this.h;
        extendedFloatingActionButton.j = z;
        ViewGroup.LayoutParams layoutParams = extendedFloatingActionButton.getLayoutParams();
        if (layoutParams == null) {
            return;
        }
        if (!z) {
            extendedFloatingActionButton.m = layoutParams.width;
            extendedFloatingActionButton.n = layoutParams.height;
        }
        w70 w70Var = this.g;
        layoutParams.width = w70Var.h().width;
        layoutParams.height = w70Var.h().height;
        ViewCompat.setPaddingRelative(extendedFloatingActionButton, w70Var.j(), extendedFloatingActionButton.getPaddingTop(), w70Var.d(), extendedFloatingActionButton.getPaddingBottom());
        extendedFloatingActionButton.requestLayout();
    }

    @Override // defpackage.qe
    public final boolean h() {
        ExtendedFloatingActionButton extendedFloatingActionButton = this.i;
        return this.h == extendedFloatingActionButton.j || extendedFloatingActionButton.getIcon() == null || TextUtils.isEmpty(extendedFloatingActionButton.getText());
    }
}
