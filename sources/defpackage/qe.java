package defpackage;

import android.animation.Animator;
import android.animation.AnimatorSet;
import android.content.Context;
import android.view.View;
import com.google.android.material.floatingactionbutton.ExtendedFloatingActionButton;
import com.google.android.material.floatingactionbutton.a;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class qe {
    public final Context a;
    public final ExtendedFloatingActionButton b;
    public final ArrayList c = new ArrayList();
    public final gv0 d;
    public x11 e;
    public x11 f;

    public qe(ExtendedFloatingActionButton extendedFloatingActionButton, gv0 gv0Var) {
        this.b = extendedFloatingActionButton;
        this.a = extendedFloatingActionButton.getContext();
        this.d = gv0Var;
    }

    public AnimatorSet a() {
        x11 x11VarB = this.f;
        if (x11VarB == null) {
            x11VarB = this.e;
            if (x11VarB == null) {
                x11VarB = x11.b(this.a, c());
                this.e = x11VarB;
            }
            x11VarB.getClass();
        }
        return b(x11VarB);
    }

    public final AnimatorSet b(x11 x11Var) {
        ArrayList arrayList = new ArrayList();
        boolean zG = x11Var.g("opacity");
        ExtendedFloatingActionButton extendedFloatingActionButton = this.b;
        if (zG) {
            arrayList.add(x11Var.d("opacity", extendedFloatingActionButton, View.ALPHA));
        }
        if (x11Var.g("scale")) {
            arrayList.add(x11Var.d("scale", extendedFloatingActionButton, View.SCALE_Y));
            arrayList.add(x11Var.d("scale", extendedFloatingActionButton, View.SCALE_X));
        }
        if (x11Var.g("width")) {
            arrayList.add(x11Var.d("width", extendedFloatingActionButton, ExtendedFloatingActionButton.p));
        }
        if (x11Var.g("height")) {
            arrayList.add(x11Var.d("height", extendedFloatingActionButton, ExtendedFloatingActionButton.q));
        }
        if (x11Var.g("paddingStart")) {
            arrayList.add(x11Var.d("paddingStart", extendedFloatingActionButton, ExtendedFloatingActionButton.r));
        }
        if (x11Var.g("paddingEnd")) {
            arrayList.add(x11Var.d("paddingEnd", extendedFloatingActionButton, ExtendedFloatingActionButton.s));
        }
        if (x11Var.g("labelOpacity")) {
            arrayList.add(x11Var.d("labelOpacity", extendedFloatingActionButton, new a(this)));
        }
        AnimatorSet animatorSet = new AnimatorSet();
        m7.a(animatorSet, arrayList);
        return animatorSet;
    }

    public int c() {
        return gf1.mtrl_extended_fab_hide_motion_spec;
    }

    public void d() {
        this.d.b = null;
    }

    public abstract void e();

    public abstract void f(Animator animator);

    public abstract void g();

    public abstract boolean h();
}
