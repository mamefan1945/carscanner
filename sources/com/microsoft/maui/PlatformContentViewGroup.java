package com.microsoft.maui;

import android.content.Context;
import android.graphics.Canvas;
import android.graphics.Path;
import android.util.AttributeSet;
import android.view.ViewGroup;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class PlatformContentViewGroup extends ViewGroup {
    private boolean hasClip;

    public PlatformContentViewGroup(Context context) {
        super(context);
        this.hasClip = false;
    }

    @Override // android.view.ViewGroup, android.view.View
    public void dispatchDraw(Canvas canvas) {
        Path clipPath;
        if (this.hasClip && (clipPath = getClipPath(canvas.getWidth(), canvas.getHeight())) != null) {
            canvas.clipPath(clipPath);
        }
        super.dispatchDraw(canvas);
    }

    public abstract Path getClipPath(int i, int i2);

    public void setHasClip(boolean z) {
        this.hasClip = z;
        invalidate();
    }

    public final void viewGroupDispatchDraw(Canvas canvas) {
        super.dispatchDraw(canvas);
    }

    public PlatformContentViewGroup(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.hasClip = false;
    }

    public PlatformContentViewGroup(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        this.hasClip = false;
    }

    public PlatformContentViewGroup(Context context, AttributeSet attributeSet, int i, int i2) {
        super(context, attributeSet, i, i2);
        this.hasClip = false;
    }
}
