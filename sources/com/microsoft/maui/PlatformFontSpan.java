package com.microsoft.maui;

import android.content.Context;
import android.graphics.Typeface;
import android.text.TextPaint;
import android.text.style.MetricAffectingSpan;
import android.util.TypedValue;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class PlatformFontSpan extends MetricAffectingSpan {
    public final Float a;
    public final Float b;
    public final Typeface c;

    public PlatformFontSpan(Context context, Typeface typeface, boolean z, float f) {
        this.c = typeface;
        this.b = Float.valueOf(TypedValue.applyDimension(z ? 2 : 1, f, context.getResources().getDisplayMetrics()));
    }

    @Override // android.text.style.CharacterStyle
    public void updateDrawState(TextPaint textPaint) {
        if (textPaint != null) {
            Typeface typeface = this.c;
            if (typeface != null) {
                textPaint.setTypeface(typeface);
            }
            Float f = this.b;
            if (f != null) {
                textPaint.setTextSize(f.floatValue());
            }
            Float f2 = this.a;
            if (f2 != null) {
                textPaint.setLetterSpacing(f2.floatValue());
            }
        }
    }

    @Override // android.text.style.MetricAffectingSpan
    public void updateMeasureState(TextPaint textPaint) {
        Typeface typeface = this.c;
        if (typeface != null) {
            textPaint.setTypeface(typeface);
        }
        Float f = this.b;
        if (f != null) {
            textPaint.setTextSize(f.floatValue());
        }
        Float f2 = this.a;
        if (f2 != null) {
            textPaint.setLetterSpacing(f2.floatValue());
        }
    }

    public PlatformFontSpan(float f) {
        this.a = Float.valueOf(f);
    }
}
