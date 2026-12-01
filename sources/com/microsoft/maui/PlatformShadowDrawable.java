package com.microsoft.maui;

import android.graphics.Canvas;
import android.graphics.Paint;
import android.graphics.Path;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface PlatformShadowDrawable {
    boolean canDrawShadow();

    void drawShadow(Canvas canvas, Paint paint, Path path);
}
