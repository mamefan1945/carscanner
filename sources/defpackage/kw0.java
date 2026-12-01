package defpackage;

import android.animation.Animator;
import android.animation.AnimatorListenerAdapter;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewOverlay;
import androidx.appcompat.widget.ActionBarOverlayLayout;
import androidx.transition.Transition;
import com.google.android.material.behavior.HideBottomViewOnScrollBehavior;
import com.google.android.material.bottomsheet.BottomSheetBehavior;
import com.google.android.material.sidesheet.SideSheetBehavior;
import com.google.android.material.transformation.ExpandableTransformationBehavior;
import java.lang.ref.WeakReference;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class kw0 extends AnimatorListenerAdapter {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ kw0(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public void onAnimationCancel(Animator animator) {
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 1:
                ActionBarOverlayLayout actionBarOverlayLayout = (ActionBarOverlayLayout) obj;
                actionBarOverlayLayout.w = null;
                actionBarOverlayLayout.j = false;
                break;
            case 7:
                ((qe) obj).d();
                break;
            default:
                super.onAnimationCancel(animator);
                break;
        }
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public void onAnimationEnd(Animator animator) {
        byte b = this.a;
        int i = 0;
        Object obj = this.b;
        switch (b) {
            case 0:
                lw0 lw0Var = (lw0) obj;
                lw0Var.view.setTranslationY(qf.HUE_RED);
                lw0Var.f(qf.HUE_RED);
                break;
            case 1:
                ActionBarOverlayLayout actionBarOverlayLayout = (ActionBarOverlayLayout) obj;
                actionBarOverlayLayout.w = null;
                actionBarOverlayLayout.j = false;
                break;
            case 2:
                super.onAnimationEnd(animator);
                ef efVar = (ef) obj;
                ViewGroup viewGroupD = vd2.d(efVar);
                k11 k11Var = viewGroupD != null ? new k11(viewGroupD) : null;
                ArrayList arrayList = efVar.l;
                int size = arrayList.size();
                while (i < size) {
                    Object obj2 = arrayList.get(i);
                    i++;
                    ((ViewOverlay) k11Var.b).remove((y32) obj2);
                }
                break;
            case 3:
                BottomSheetBehavior bottomSheetBehavior = (BottomSheetBehavior) obj;
                bottomSheetBehavior.j(5);
                WeakReference weakReference = bottomSheetBehavior.W;
                if (weakReference != null && weakReference.get() != null) {
                    ((View) bottomSheetBehavior.W.get()).requestLayout();
                    break;
                }
                break;
            case 4:
            case 9:
            case 10:
            default:
                super.onAnimationEnd(animator);
                break;
            case 5:
                o10 o10Var = (o10) obj;
                o10Var.p();
                o10Var.r.start();
                break;
            case 6:
                ((ExpandableTransformationBehavior) obj).b = null;
                break;
            case 7:
                ((qe) obj).e();
                break;
            case 8:
                ((HideBottomViewOnScrollBehavior) obj).i = null;
                break;
            case 11:
                View view = (View) obj;
                if (view != null) {
                    view.setVisibility(0);
                }
                break;
            case 12:
                SideSheetBehavior sideSheetBehavior = (SideSheetBehavior) obj;
                sideSheetBehavior.a(5);
                WeakReference weakReference2 = sideSheetBehavior.p;
                if (weakReference2 != null && weakReference2.get() != null) {
                    ((View) sideSheetBehavior.p.get()).requestLayout();
                    break;
                }
                break;
            case 13:
                ((Transition) obj).end();
                animator.removeListener(this);
                break;
        }
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public void onAnimationRepeat(Animator animator) {
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 4:
                super.onAnimationRepeat(animator);
                um umVar = (um) obj;
                umVar.e = (umVar.e + 4) % umVar.d.indicatorColors.length;
                break;
            case 9:
                super.onAnimationRepeat(animator);
                cs0 cs0Var = (cs0) obj;
                cs0Var.d = (cs0Var.d + 1) % cs0Var.c.indicatorColors.length;
                cs0Var.e = true;
                break;
            case 10:
                super.onAnimationRepeat(animator);
                ds0 ds0Var = (ds0) obj;
                ds0Var.e = (ds0Var.e + 1) % ds0Var.d.indicatorColors.length;
                ds0Var.f = true;
                break;
            default:
                super.onAnimationRepeat(animator);
                break;
        }
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public void onAnimationStart(Animator animator) {
        switch (this.a) {
            case 7:
                ((qe) this.b).f(animator);
                break;
            default:
                super.onAnimationStart(animator);
                break;
        }
    }
}
