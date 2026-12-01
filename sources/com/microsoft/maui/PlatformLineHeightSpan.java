package com.microsoft.maui;

import android.content.Context;
import android.graphics.Paint;
import android.text.style.LineHeightSpan;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class PlatformLineHeightSpan implements LineHeightSpan {
    public final float a;
    public final Float b;

    public PlatformLineHeightSpan(Context context, float f, float f2) {
        this.a = f;
        Paint.FontMetrics fontMetrics = PlatformInterop.getFontMetrics(context, f2);
        this.b = fontMetrics != null ? Float.valueOf(fontMetrics.top) : null;
    }

    @Override // android.text.style.LineHeightSpan
    public void chooseHeight(CharSequence charSequence, int i, int i2, int i3, int i4, Paint.FontMetricsInt fontMetricsInt) {
        if (fontMetricsInt != null) {
            Float f = this.b;
            fontMetricsInt.ascent = (int) ((f != null ? f.floatValue() : fontMetricsInt.top) * this.a);
        }
    }
}
