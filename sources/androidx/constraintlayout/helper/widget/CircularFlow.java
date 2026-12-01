package androidx.constraintlayout.helper.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.util.AttributeSet;
import android.util.Log;
import android.view.View;
import androidx.constraintlayout.widget.ConstraintLayout;
import androidx.constraintlayout.widget.ConstraintSet;
import androidx.constraintlayout.widget.VirtualLayout;
import defpackage.gi1;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class CircularFlow extends VirtualLayout {
    public static int n;
    public static float o;
    public ConstraintLayout d;
    public int e;
    public float[] f;
    public int[] g;
    public int h;
    public int i;
    public String j;
    public String k;
    public Float l;
    public Integer m;

    public CircularFlow(Context context) {
        super(context);
    }

    private void setAngles(String str) {
        if (str == null) {
            return;
        }
        int i = 0;
        this.i = 0;
        while (true) {
            int iIndexOf = str.indexOf(44, i);
            if (iIndexOf == -1) {
                f(str.substring(i).trim());
                return;
            } else {
                f(str.substring(i, iIndexOf).trim());
                i = iIndexOf + 1;
            }
        }
    }

    private void setRadius(String str) {
        if (str == null) {
            return;
        }
        int i = 0;
        this.h = 0;
        while (true) {
            int iIndexOf = str.indexOf(44, i);
            if (iIndexOf == -1) {
                g(str.substring(i).trim());
                return;
            } else {
                g(str.substring(i, iIndexOf).trim());
                i = iIndexOf + 1;
            }
        }
    }

    public void addViewToCircularFlow(View view, int i, float f) {
        if (containsId(view.getId())) {
            return;
        }
        addView(view);
        this.i++;
        float[] angles = getAngles();
        this.f = angles;
        angles[this.i - 1] = f;
        this.h++;
        int[] radius = getRadius();
        this.g = radius;
        radius[this.h - 1] = (int) (i * this.myContext.getResources().getDisplayMetrics().density);
        h();
    }

    public final void f(String str) {
        float[] fArrCopyOf;
        if (str == null || str.length() == 0 || this.myContext == null || (fArrCopyOf = this.f) == null) {
            return;
        }
        if (this.i + 1 > fArrCopyOf.length) {
            fArrCopyOf = Arrays.copyOf(fArrCopyOf, fArrCopyOf.length + 1);
            this.f = fArrCopyOf;
        }
        fArrCopyOf[this.i] = Integer.parseInt(str);
        this.i++;
    }

    public final void g(String str) {
        int[] iArrCopyOf;
        if (str == null || str.length() == 0 || this.myContext == null || (iArrCopyOf = this.g) == null) {
            return;
        }
        if (this.h + 1 > iArrCopyOf.length) {
            iArrCopyOf = Arrays.copyOf(iArrCopyOf, iArrCopyOf.length + 1);
            this.g = iArrCopyOf;
        }
        iArrCopyOf[this.h] = (int) (Integer.parseInt(str) * this.myContext.getResources().getDisplayMetrics().density);
        this.h++;
    }

    public float[] getAngles() {
        return Arrays.copyOf(this.f, this.i);
    }

    public int[] getRadius() {
        return Arrays.copyOf(this.g, this.h);
    }

    public final void h() {
        this.d = (ConstraintLayout) getParent();
        for (int i = 0; i < this.mCount; i++) {
            View viewById = this.d.getViewById(this.mIds[i]);
            if (viewById != null) {
                int i2 = n;
                float f = o;
                int[] iArr = this.g;
                if (iArr == null || i >= iArr.length) {
                    Integer num = this.m;
                    if (num == null || num.intValue() == -1) {
                        Log.e("CircularFlow", "Added radius to view with id: " + this.mMap.get(Integer.valueOf(viewById.getId())));
                    } else {
                        this.h++;
                        if (this.g == null) {
                            this.g = new int[1];
                        }
                        int[] radius = getRadius();
                        this.g = radius;
                        radius[this.h - 1] = i2;
                    }
                } else {
                    i2 = iArr[i];
                }
                float[] fArr = this.f;
                if (fArr == null || i >= fArr.length) {
                    Float f2 = this.l;
                    if (f2 == null || f2.floatValue() == -1.0f) {
                        Log.e("CircularFlow", "Added angle to view with id: " + this.mMap.get(Integer.valueOf(viewById.getId())));
                    } else {
                        this.i++;
                        if (this.f == null) {
                            this.f = new float[1];
                        }
                        float[] angles = getAngles();
                        this.f = angles;
                        angles[this.i - 1] = f;
                    }
                } else {
                    f = fArr[i];
                }
                ConstraintLayout.LayoutParams layoutParams = (ConstraintLayout.LayoutParams) viewById.getLayoutParams();
                layoutParams.circleAngle = f;
                layoutParams.circleConstraint = this.e;
                layoutParams.circleRadius = i2;
                viewById.setLayoutParams(layoutParams);
            }
        }
        applyLayoutFeatures();
    }

    @Override // androidx.constraintlayout.widget.VirtualLayout, androidx.constraintlayout.widget.ConstraintHelper
    public final void init(AttributeSet attributeSet) {
        super.init(attributeSet);
        if (attributeSet != null) {
            TypedArray typedArrayObtainStyledAttributes = getContext().obtainStyledAttributes(attributeSet, gi1.ConstraintLayout_Layout);
            int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
            for (int i = 0; i < indexCount; i++) {
                int index = typedArrayObtainStyledAttributes.getIndex(i);
                if (index == gi1.ConstraintLayout_Layout_circularflow_viewCenter) {
                    this.e = typedArrayObtainStyledAttributes.getResourceId(index, 0);
                } else if (index == gi1.ConstraintLayout_Layout_circularflow_angles) {
                    String string = typedArrayObtainStyledAttributes.getString(index);
                    this.j = string;
                    setAngles(string);
                } else if (index == gi1.ConstraintLayout_Layout_circularflow_radiusInDP) {
                    String string2 = typedArrayObtainStyledAttributes.getString(index);
                    this.k = string2;
                    setRadius(string2);
                } else if (index == gi1.ConstraintLayout_Layout_circularflow_defaultAngle) {
                    Float fValueOf = Float.valueOf(typedArrayObtainStyledAttributes.getFloat(index, o));
                    this.l = fValueOf;
                    setDefaultAngle(fValueOf.floatValue());
                } else if (index == gi1.ConstraintLayout_Layout_circularflow_defaultRadius) {
                    Integer numValueOf = Integer.valueOf(typedArrayObtainStyledAttributes.getDimensionPixelSize(index, n));
                    this.m = numValueOf;
                    setDefaultRadius(numValueOf.intValue());
                }
            }
            typedArrayObtainStyledAttributes.recycle();
        }
    }

    public boolean isUpdatable(View view) {
        return containsId(view.getId()) && indexFromId(view.getId()) != -1;
    }

    @Override // androidx.constraintlayout.widget.VirtualLayout, androidx.constraintlayout.widget.ConstraintHelper, android.view.View
    public final void onAttachedToWindow() {
        super.onAttachedToWindow();
        String str = this.j;
        if (str != null) {
            this.f = new float[1];
            setAngles(str);
        }
        String str2 = this.k;
        if (str2 != null) {
            this.g = new int[1];
            setRadius(str2);
        }
        Float f = this.l;
        if (f != null) {
            setDefaultAngle(f.floatValue());
        }
        Integer num = this.m;
        if (num != null) {
            setDefaultRadius(num.intValue());
        }
        h();
    }

    @Override // androidx.constraintlayout.widget.ConstraintHelper
    public final int removeView(View view) {
        int iRemoveView = super.removeView(view);
        if (iRemoveView == -1) {
            return iRemoveView;
        }
        ConstraintSet constraintSet = new ConstraintSet();
        constraintSet.clone(this.d);
        constraintSet.clear(view.getId(), 8);
        constraintSet.applyTo(this.d);
        float[] fArr = this.f;
        if (iRemoveView < fArr.length) {
            if (fArr != null && iRemoveView >= 0 && iRemoveView < this.i) {
                float[] fArr2 = new float[fArr.length - 1];
                int i = 0;
                for (int i2 = 0; i2 < fArr.length; i2++) {
                    if (i2 != iRemoveView) {
                        fArr2[i] = fArr[i2];
                        i++;
                    }
                }
                fArr = fArr2;
            }
            this.f = fArr;
            this.i--;
        }
        int[] iArr = this.g;
        if (iRemoveView < iArr.length) {
            if (iArr != null && iRemoveView >= 0 && iRemoveView < this.h) {
                int[] iArr2 = new int[iArr.length - 1];
                int i3 = 0;
                for (int i4 = 0; i4 < iArr.length; i4++) {
                    if (i4 != iRemoveView) {
                        iArr2[i3] = iArr[i4];
                        i3++;
                    }
                }
                iArr = iArr2;
            }
            this.g = iArr;
            this.h--;
        }
        h();
        return iRemoveView;
    }

    public void setDefaultAngle(float f) {
        o = f;
    }

    public void setDefaultRadius(int i) {
        n = i;
    }

    public void updateAngle(View view, float f) {
        if (!isUpdatable(view)) {
            Log.e("CircularFlow", "It was not possible to update angle to view with id: " + view.getId());
            return;
        }
        int iIndexFromId = indexFromId(view.getId());
        if (iIndexFromId > this.f.length) {
            return;
        }
        float[] angles = getAngles();
        this.f = angles;
        angles[iIndexFromId] = f;
        h();
    }

    public void updateRadius(View view, int i) {
        if (!isUpdatable(view)) {
            Log.e("CircularFlow", "It was not possible to update radius to view with id: " + view.getId());
            return;
        }
        int iIndexFromId = indexFromId(view.getId());
        if (iIndexFromId > this.g.length) {
            return;
        }
        int[] radius = getRadius();
        this.g = radius;
        radius[iIndexFromId] = (int) (i * this.myContext.getResources().getDisplayMetrics().density);
        h();
    }

    public void updateReference(View view, int i, float f) {
        if (!isUpdatable(view)) {
            Log.e("CircularFlow", "It was not possible to update radius and angle to view with id: " + view.getId());
            return;
        }
        int iIndexFromId = indexFromId(view.getId());
        if (getAngles().length > iIndexFromId) {
            float[] angles = getAngles();
            this.f = angles;
            angles[iIndexFromId] = f;
        }
        if (getRadius().length > iIndexFromId) {
            int[] radius = getRadius();
            this.g = radius;
            radius[iIndexFromId] = (int) (i * this.myContext.getResources().getDisplayMetrics().density);
        }
        h();
    }

    public CircularFlow(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
    }

    public CircularFlow(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
    }
}
