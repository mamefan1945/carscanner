package defpackage;

import android.R;
import android.content.Context;
import android.content.res.TypedArray;
import android.util.AttributeSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ve {
    public int hideAnimationBehavior;
    public int[] indicatorColors;
    public int indicatorTrackGapSize;
    public int showAnimationBehavior;
    public int trackColor;
    public int trackCornerRadius;
    public int trackThickness;

    public ve(Context context, AttributeSet attributeSet, int i, int i2) {
        this.indicatorColors = new int[0];
        int dimensionPixelSize = context.getResources().getDimensionPixelSize(ag1.mtrl_progress_track_thickness);
        int[] iArr = di1.BaseProgressIndicator;
        y12.a(context, attributeSet, i, i2);
        y12.b(context, attributeSet, iArr, i, i2, new int[0]);
        TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, iArr, i, i2);
        this.trackThickness = nx0.c(context, typedArrayObtainStyledAttributes, di1.BaseProgressIndicator_trackThickness, dimensionPixelSize);
        this.trackCornerRadius = Math.min(nx0.c(context, typedArrayObtainStyledAttributes, di1.BaseProgressIndicator_trackCornerRadius, 0), this.trackThickness / 2);
        this.showAnimationBehavior = typedArrayObtainStyledAttributes.getInt(di1.BaseProgressIndicator_showAnimationBehavior, 0);
        this.hideAnimationBehavior = typedArrayObtainStyledAttributes.getInt(di1.BaseProgressIndicator_hideAnimationBehavior, 0);
        this.indicatorTrackGapSize = typedArrayObtainStyledAttributes.getDimensionPixelSize(di1.BaseProgressIndicator_indicatorTrackGapSize, 0);
        int i3 = di1.BaseProgressIndicator_indicatorColor;
        if (!typedArrayObtainStyledAttributes.hasValue(i3)) {
            this.indicatorColors = new int[]{ix0.c(context, nf1.colorPrimary, -1)};
        } else if (typedArrayObtainStyledAttributes.peekValue(i3).type != 1) {
            this.indicatorColors = new int[]{typedArrayObtainStyledAttributes.getColor(i3, -1)};
        } else {
            int[] intArray = context.getResources().getIntArray(typedArrayObtainStyledAttributes.getResourceId(i3, -1));
            this.indicatorColors = intArray;
            if (intArray.length == 0) {
                jj1.h("indicatorColors cannot be empty when indicatorColor is not used.");
                throw null;
            }
        }
        int i4 = di1.BaseProgressIndicator_trackColor;
        if (typedArrayObtainStyledAttributes.hasValue(i4)) {
            this.trackColor = typedArrayObtainStyledAttributes.getColor(i4, -1);
        } else {
            this.trackColor = this.indicatorColors[0];
            TypedArray typedArrayObtainStyledAttributes2 = context.getTheme().obtainStyledAttributes(new int[]{R.attr.disabledAlpha});
            float f = typedArrayObtainStyledAttributes2.getFloat(0, 0.2f);
            typedArrayObtainStyledAttributes2.recycle();
            this.trackColor = ix0.a(this.trackColor, (int) (f * 255.0f));
        }
        typedArrayObtainStyledAttributes.recycle();
    }

    public void a() {
        if (this.indicatorTrackGapSize >= 0) {
            return;
        }
        jj1.h("indicatorTrackGapSize must be >= 0.");
    }
}
