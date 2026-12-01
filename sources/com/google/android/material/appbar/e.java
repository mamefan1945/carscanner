package com.google.android.material.appbar;

import android.graphics.Rect;
import android.view.View;
import androidx.core.view.ViewCompat;
import defpackage.qf;
import defpackage.y23;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e extends AppBarLayout.ChildScrollEffect {
    public final Rect a = new Rect();
    public final Rect b = new Rect();

    @Override // com.google.android.material.appbar.AppBarLayout.ChildScrollEffect
    public final void onOffsetChanged(AppBarLayout appBarLayout, View view, float f) {
        Rect rect = this.a;
        view.getDrawingRect(rect);
        appBarLayout.offsetDescendantRectToMyCoords(view, rect);
        rect.offset(0, -appBarLayout.getTopInset());
        float fAbs = rect.top - Math.abs(f);
        if (fAbs > qf.HUE_RED) {
            ViewCompat.setClipBounds(view, null);
            view.setTranslationY(qf.HUE_RED);
            view.setVisibility(0);
            return;
        }
        float fH = 1.0f - y23.h(Math.abs(fAbs / rect.height()), qf.HUE_RED, 1.0f);
        float fHeight = (-fAbs) - ((rect.height() * 0.3f) * (1.0f - (fH * fH)));
        view.setTranslationY(fHeight);
        Rect rect2 = this.b;
        view.getDrawingRect(rect2);
        rect2.offset(0, (int) (-fHeight));
        if (fHeight >= rect2.height()) {
            view.setVisibility(4);
        } else {
            view.setVisibility(0);
        }
        ViewCompat.setClipBounds(view, rect2);
    }
}
