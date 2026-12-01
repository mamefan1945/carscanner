package com.google.android.material.appbar;

import android.view.View;
import android.widget.FrameLayout;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowInsetsCompat;
import defpackage.b2;
import defpackage.jc2;
import defpackage.jo;
import defpackage.ko;
import defpackage.y23;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f implements AppBarLayout.OnOffsetChangedListener {
    public final /* synthetic */ CollapsingToolbarLayout a;

    public f(CollapsingToolbarLayout collapsingToolbarLayout) {
        this.a = collapsingToolbarLayout;
    }

    @Override // com.google.android.material.appbar.AppBarLayout.OnOffsetChangedListener, defpackage.u7
    public final void onOffsetChanged(AppBarLayout appBarLayout, int i) {
        CollapsingToolbarLayout collapsingToolbarLayout = this.a;
        jo joVar = collapsingToolbarLayout.k;
        collapsingToolbarLayout.y = i;
        WindowInsetsCompat windowInsetsCompat = collapsingToolbarLayout.A;
        int systemWindowInsetTop = windowInsetsCompat != null ? windowInsetsCompat.getSystemWindowInsetTop() : 0;
        int childCount = collapsingToolbarLayout.getChildCount();
        for (int i2 = 0; i2 < childCount; i2++) {
            View childAt = collapsingToolbarLayout.getChildAt(i2);
            ko koVar = (ko) childAt.getLayoutParams();
            jc2 jc2VarB = CollapsingToolbarLayout.b(childAt);
            int i3 = koVar.a;
            if (i3 == 1) {
                jc2VarB.b(y23.i(-i, 0, ((collapsingToolbarLayout.getHeight() - CollapsingToolbarLayout.b(childAt).b) - childAt.getHeight()) - ((FrameLayout.LayoutParams) ((ko) childAt.getLayoutParams())).bottomMargin));
            } else if (i3 == 2) {
                jc2VarB.b(Math.round((-i) * koVar.b));
            }
        }
        collapsingToolbarLayout.d();
        if (collapsingToolbarLayout.p != null && systemWindowInsetTop > 0) {
            ViewCompat.postInvalidateOnAnimation(collapsingToolbarLayout);
        }
        int height = collapsingToolbarLayout.getHeight();
        int minimumHeight = (height - ViewCompat.getMinimumHeight(collapsingToolbarLayout)) - systemWindowInsetTop;
        float scrimVisibleHeightTrigger = height - collapsingToolbarLayout.getScrimVisibleHeightTrigger();
        float f = minimumHeight;
        float fMin = Math.min(1.0f, scrimVisibleHeightTrigger / f);
        joVar.d = fMin;
        joVar.e = b2.g(1.0f, fMin, 0.5f, fMin);
        joVar.f = collapsingToolbarLayout.y + minimumHeight;
        joVar.p(Math.abs(i) / f);
    }
}
