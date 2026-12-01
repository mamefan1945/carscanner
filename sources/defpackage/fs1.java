package defpackage;

import android.animation.Animator;
import android.animation.AnimatorListenerAdapter;
import android.view.View;
import com.google.android.material.search.SearchBar;
import com.google.android.material.search.SearchView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fs1 extends AnimatorListenerAdapter {
    public final /* synthetic */ byte a;
    public final /* synthetic */ hs1 b;

    public /* synthetic */ fs1(hs1 hs1Var, byte b) {
        this.a = b;
        this.b = hs1Var;
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationEnd(Animator animator) {
        byte b = this.a;
        hs1 hs1Var = this.b;
        switch (b) {
            case 0:
                SearchView searchView = hs1Var.a;
                SearchView searchView2 = hs1Var.a;
                if (!searchView.b()) {
                    searchView2.e();
                }
                searchView2.setTransitionState(cs1.SHOWN);
                break;
            case 1:
                hs1Var.c.setVisibility(8);
                SearchView searchView3 = hs1Var.a;
                if (!searchView3.b()) {
                    searchView3.a();
                }
                searchView3.setTransitionState(cs1.HIDDEN);
                break;
            case 2:
                SearchView searchView4 = hs1Var.a;
                SearchView searchView5 = hs1Var.a;
                if (!searchView4.b()) {
                    searchView5.e();
                }
                searchView5.setTransitionState(cs1.SHOWN);
                break;
            default:
                hs1Var.c.setVisibility(8);
                SearchView searchView6 = hs1Var.a;
                if (!searchView6.b()) {
                    searchView6.a();
                }
                searchView6.setTransitionState(cs1.HIDDEN);
                break;
        }
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationStart(Animator animator) {
        byte b = this.a;
        hs1 hs1Var = this.b;
        switch (b) {
            case 0:
                hs1Var.c.setVisibility(0);
                SearchBar searchBar = hs1Var.o;
                searchBar.a0.getClass();
                View centerView = searchBar.getCenterView();
                if (centerView != null) {
                    centerView.setAlpha(qf.HUE_RED);
                }
                break;
            case 1:
                hs1Var.a.setTransitionState(cs1.HIDING);
                break;
            case 2:
                hs1Var.c.setVisibility(0);
                hs1Var.a.setTransitionState(cs1.SHOWING);
                break;
            default:
                hs1Var.a.setTransitionState(cs1.HIDING);
                break;
        }
    }
}
