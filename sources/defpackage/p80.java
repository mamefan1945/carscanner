package defpackage;

import android.animation.Animator;
import android.animation.AnimatorListenerAdapter;
import android.view.View;
import androidx.recyclerview.widget.n;
import com.google.android.material.internal.ClippableRoundedCornerLayout;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p80 extends AnimatorListenerAdapter {
    public final /* synthetic */ byte a;
    public boolean b;
    public final /* synthetic */ Object c;

    public p80(n nVar) {
        this.a = (byte) 1;
        this.c = nVar;
        this.b = false;
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public void onAnimationCancel(Animator animator) {
        switch (this.a) {
            case 1:
                this.b = true;
                break;
            default:
                super.onAnimationCancel(animator);
                break;
        }
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationEnd(Animator animator) {
        byte b = this.a;
        Object obj = this.c;
        switch (b) {
            case 0:
                if (!this.b) {
                    ((View) obj).setVisibility(4);
                }
                break;
            case 1:
                n nVar = (n) obj;
                if (this.b) {
                    this.b = false;
                } else if (((Float) nVar.z.getAnimatedValue()).floatValue() != qf.HUE_RED) {
                    nVar.A = (byte) 2;
                    nVar.s.invalidate();
                } else {
                    nVar.A = (byte) 0;
                    nVar.d(0);
                }
                break;
            default:
                hs1 hs1Var = (hs1) obj;
                hs1Var.j(this.b ? 1.0f : 0.0f);
                ClippableRoundedCornerLayout clippableRoundedCornerLayout = hs1Var.c;
                clippableRoundedCornerLayout.a = null;
                clippableRoundedCornerLayout.b = qf.HUE_RED;
                clippableRoundedCornerLayout.invalidate();
                break;
        }
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public void onAnimationStart(Animator animator) {
        byte b = this.a;
        Object obj = this.c;
        switch (b) {
            case 0:
                if (this.b) {
                    ((View) obj).setVisibility(0);
                }
                break;
            case 1:
            default:
                super.onAnimationStart(animator);
                break;
            case 2:
                ((hs1) obj).j(this.b ? qf.HUE_RED : 1.0f);
                break;
        }
    }

    public p80(hs1 hs1Var, boolean z) {
        this.a = (byte) 2;
        this.c = hs1Var;
        this.b = z;
    }

    public p80(View view, boolean z) {
        this.a = (byte) 0;
        this.b = z;
        this.c = view;
    }
}
