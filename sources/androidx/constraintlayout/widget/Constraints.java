package androidx.constraintlayout.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.util.AttributeSet;
import android.util.Log;
import android.view.ViewGroup;
import defpackage.gi1;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Constraints extends ViewGroup {
    public static final String TAG = "Constraints";
    public ConstraintSet a;

    public Constraints(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        Log.v(TAG, " ################# init");
        super.setVisibility(8);
    }

    @Override // android.view.ViewGroup
    public final ViewGroup.LayoutParams generateDefaultLayoutParams() {
        return new LayoutParams(-2, -2);
    }

    @Override // android.view.ViewGroup
    public final ViewGroup.LayoutParams generateLayoutParams(AttributeSet attributeSet) {
        return new LayoutParams(getContext(), attributeSet);
    }

    public ConstraintSet getConstraintSet() {
        ConstraintSet constraintSet = this.a;
        if (constraintSet == null) {
            constraintSet = new ConstraintSet();
            this.a = constraintSet;
        }
        constraintSet.clone(this);
        return this.a;
    }

    @Override // android.view.ViewGroup
    public final ViewGroup.LayoutParams generateLayoutParams(ViewGroup.LayoutParams layoutParams) {
        return new ConstraintLayout.LayoutParams(layoutParams);
    }

    public Constraints(Context context) {
        super(context);
        super.setVisibility(8);
    }

    public Constraints(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        Log.v(TAG, " ################# init");
        super.setVisibility(8);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class LayoutParams extends ConstraintLayout.LayoutParams {
        public float alpha;
        public boolean applyElevation;
        public float elevation;
        public float rotation;
        public float rotationX;
        public float rotationY;
        public float scaleX;
        public float scaleY;
        public float transformPivotX;
        public float transformPivotY;
        public float translationX;
        public float translationY;
        public float translationZ;

        public LayoutParams(Context context, AttributeSet attributeSet) {
            super(context, attributeSet);
            this.alpha = 1.0f;
            this.applyElevation = false;
            this.elevation = qf.HUE_RED;
            this.rotation = qf.HUE_RED;
            this.rotationX = qf.HUE_RED;
            this.rotationY = qf.HUE_RED;
            this.scaleX = 1.0f;
            this.scaleY = 1.0f;
            this.transformPivotX = qf.HUE_RED;
            this.transformPivotY = qf.HUE_RED;
            this.translationX = qf.HUE_RED;
            this.translationY = qf.HUE_RED;
            this.translationZ = qf.HUE_RED;
            TypedArray typedArrayObtainStyledAttributes = context.obtainStyledAttributes(attributeSet, gi1.ConstraintSet);
            int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
            for (int i = 0; i < indexCount; i++) {
                int index = typedArrayObtainStyledAttributes.getIndex(i);
                if (index == gi1.ConstraintSet_android_alpha) {
                    this.alpha = typedArrayObtainStyledAttributes.getFloat(index, this.alpha);
                } else if (index == gi1.ConstraintSet_android_elevation) {
                    this.elevation = typedArrayObtainStyledAttributes.getFloat(index, this.elevation);
                    this.applyElevation = true;
                } else if (index == gi1.ConstraintSet_android_rotationX) {
                    this.rotationX = typedArrayObtainStyledAttributes.getFloat(index, this.rotationX);
                } else if (index == gi1.ConstraintSet_android_rotationY) {
                    this.rotationY = typedArrayObtainStyledAttributes.getFloat(index, this.rotationY);
                } else if (index == gi1.ConstraintSet_android_rotation) {
                    this.rotation = typedArrayObtainStyledAttributes.getFloat(index, this.rotation);
                } else if (index == gi1.ConstraintSet_android_scaleX) {
                    this.scaleX = typedArrayObtainStyledAttributes.getFloat(index, this.scaleX);
                } else if (index == gi1.ConstraintSet_android_scaleY) {
                    this.scaleY = typedArrayObtainStyledAttributes.getFloat(index, this.scaleY);
                } else if (index == gi1.ConstraintSet_android_transformPivotX) {
                    this.transformPivotX = typedArrayObtainStyledAttributes.getFloat(index, this.transformPivotX);
                } else if (index == gi1.ConstraintSet_android_transformPivotY) {
                    this.transformPivotY = typedArrayObtainStyledAttributes.getFloat(index, this.transformPivotY);
                } else if (index == gi1.ConstraintSet_android_translationX) {
                    this.translationX = typedArrayObtainStyledAttributes.getFloat(index, this.translationX);
                } else if (index == gi1.ConstraintSet_android_translationY) {
                    this.translationY = typedArrayObtainStyledAttributes.getFloat(index, this.translationY);
                } else if (index == gi1.ConstraintSet_android_translationZ) {
                    this.translationZ = typedArrayObtainStyledAttributes.getFloat(index, this.translationZ);
                }
            }
            typedArrayObtainStyledAttributes.recycle();
        }

        public LayoutParams(LayoutParams layoutParams) {
            super(layoutParams);
            this.alpha = 1.0f;
            this.applyElevation = false;
            this.elevation = qf.HUE_RED;
            this.rotation = qf.HUE_RED;
            this.rotationX = qf.HUE_RED;
            this.rotationY = qf.HUE_RED;
            this.scaleX = 1.0f;
            this.scaleY = 1.0f;
            this.transformPivotX = qf.HUE_RED;
            this.transformPivotY = qf.HUE_RED;
            this.translationX = qf.HUE_RED;
            this.translationY = qf.HUE_RED;
            this.translationZ = qf.HUE_RED;
        }

        public LayoutParams(int i, int i2) {
            super(i, i2);
            this.alpha = 1.0f;
            this.applyElevation = false;
            this.elevation = qf.HUE_RED;
            this.rotation = qf.HUE_RED;
            this.rotationX = qf.HUE_RED;
            this.rotationY = qf.HUE_RED;
            this.scaleX = 1.0f;
            this.scaleY = 1.0f;
            this.transformPivotX = qf.HUE_RED;
            this.transformPivotY = qf.HUE_RED;
            this.translationX = qf.HUE_RED;
            this.translationY = qf.HUE_RED;
            this.translationZ = qf.HUE_RED;
        }
    }

    @Override // android.view.ViewGroup, android.view.View
    public void onLayout(boolean z, int i, int i2, int i3, int i4) {
    }
}
