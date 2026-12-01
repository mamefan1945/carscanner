package androidx.constraintlayout.helper.widget;

import android.content.Context;
import android.content.res.TypedArray;
import android.graphics.Canvas;
import android.graphics.Paint;
import android.util.AttributeSet;
import android.view.View;
import android.view.ViewGroup;
import androidx.constraintlayout.widget.ConstraintLayout;
import androidx.constraintlayout.widget.VirtualLayout;
import defpackage.gi1;
import defpackage.oz1;
import defpackage.qf;
import java.lang.reflect.Array;
import java.util.Arrays;
import java.util.HashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Grid extends VirtualLayout {
    public static final int HORIZONTAL = 0;
    public static final int VERTICAL = 1;
    public View[] d;
    public ConstraintLayout e;
    public int f;
    public int g;
    public int h;
    public int i;
    public String j;
    public String k;
    public String l;
    public String m;
    public float n;
    public float o;
    public int p;
    public int q;
    public boolean[][] r;
    public final HashSet s;
    public int[] t;

    public Grid(Context context) {
        super(context);
        this.q = 0;
        this.s = new HashSet();
    }

    public static void f(View view) {
        ConstraintLayout.LayoutParams layoutParams = (ConstraintLayout.LayoutParams) view.getLayoutParams();
        layoutParams.horizontalWeight = -1.0f;
        layoutParams.leftToRight = -1;
        layoutParams.leftToLeft = -1;
        layoutParams.rightToLeft = -1;
        layoutParams.rightToRight = -1;
        ((ViewGroup.MarginLayoutParams) layoutParams).leftMargin = -1;
        view.setLayoutParams(layoutParams);
    }

    public static void g(View view) {
        ConstraintLayout.LayoutParams layoutParams = (ConstraintLayout.LayoutParams) view.getLayoutParams();
        layoutParams.verticalWeight = -1.0f;
        layoutParams.topToBottom = -1;
        layoutParams.topToTop = -1;
        layoutParams.bottomToTop = -1;
        layoutParams.bottomToBottom = -1;
        ((ViewGroup.MarginLayoutParams) layoutParams).topMargin = -1;
        view.setLayoutParams(layoutParams);
    }

    private int getNextPosition() {
        boolean z = false;
        int i = 0;
        while (!z) {
            i = this.q;
            if (i >= this.f * this.h) {
                return -1;
            }
            int iK = k(i);
            int iJ = j(this.q);
            boolean[] zArr = this.r[iK];
            if (zArr[iJ]) {
                zArr[iJ] = false;
                z = true;
            }
            this.q++;
        }
        return i;
    }

    public static int[][] o(String str) {
        String[] strArrSplit = str.split(",");
        int[][] iArr = (int[][]) Array.newInstance((Class<?>) Integer.TYPE, strArrSplit.length, 3);
        for (int i = 0; i < strArrSplit.length; i++) {
            String[] strArrSplit2 = strArrSplit[i].trim().split(":");
            String[] strArrSplit3 = strArrSplit2[1].split("x");
            iArr[i][0] = Integer.parseInt(strArrSplit2[0]);
            iArr[i][1] = Integer.parseInt(strArrSplit3[0]);
            iArr[i][2] = Integer.parseInt(strArrSplit3[1]);
        }
        return iArr;
    }

    public static float[] p(int i, String str) {
        if (str == null || str.trim().isEmpty()) {
            return null;
        }
        String[] strArrSplit = str.split(",");
        if (strArrSplit.length != i) {
            return null;
        }
        float[] fArr = new float[i];
        for (int i2 = 0; i2 < i; i2++) {
            fArr[i2] = Float.parseFloat(strArrSplit[i2].trim());
        }
        return fArr;
    }

    private void setBoxViewHorizontalChains() {
        int i;
        int id = getId();
        int iMax = Math.max(this.f, this.h);
        float[] fArrP = p(this.h, this.m);
        int i2 = 0;
        ConstraintLayout.LayoutParams layoutParams = (ConstraintLayout.LayoutParams) this.d[0].getLayoutParams();
        if (this.h == 1) {
            f(this.d[0]);
            layoutParams.leftToLeft = id;
            layoutParams.rightToRight = id;
            this.d[0].setLayoutParams(layoutParams);
            return;
        }
        while (true) {
            i = this.h;
            if (i2 >= i) {
                break;
            }
            ConstraintLayout.LayoutParams layoutParams2 = (ConstraintLayout.LayoutParams) this.d[i2].getLayoutParams();
            f(this.d[i2]);
            if (fArrP != null) {
                layoutParams2.horizontalWeight = fArrP[i2];
            }
            if (i2 > 0) {
                layoutParams2.leftToRight = this.t[i2 - 1];
            } else {
                layoutParams2.leftToLeft = id;
            }
            if (i2 < this.h - 1) {
                layoutParams2.rightToLeft = this.t[i2 + 1];
            } else {
                layoutParams2.rightToRight = id;
            }
            if (i2 > 0) {
                ((ViewGroup.MarginLayoutParams) layoutParams2).leftMargin = (int) this.n;
            }
            this.d[i2].setLayoutParams(layoutParams2);
            i2++;
        }
        while (i < iMax) {
            ConstraintLayout.LayoutParams layoutParams3 = (ConstraintLayout.LayoutParams) this.d[i].getLayoutParams();
            f(this.d[i]);
            layoutParams3.leftToLeft = id;
            layoutParams3.rightToRight = id;
            this.d[i].setLayoutParams(layoutParams3);
            i++;
        }
    }

    private void setBoxViewVerticalChains() {
        int i;
        int id = getId();
        int iMax = Math.max(this.f, this.h);
        float[] fArrP = p(this.f, this.l);
        int i2 = 0;
        if (this.f == 1) {
            ConstraintLayout.LayoutParams layoutParams = (ConstraintLayout.LayoutParams) this.d[0].getLayoutParams();
            g(this.d[0]);
            layoutParams.topToTop = id;
            layoutParams.bottomToBottom = id;
            this.d[0].setLayoutParams(layoutParams);
            return;
        }
        while (true) {
            i = this.f;
            if (i2 >= i) {
                break;
            }
            ConstraintLayout.LayoutParams layoutParams2 = (ConstraintLayout.LayoutParams) this.d[i2].getLayoutParams();
            g(this.d[i2]);
            if (fArrP != null) {
                layoutParams2.verticalWeight = fArrP[i2];
            }
            if (i2 > 0) {
                layoutParams2.topToBottom = this.t[i2 - 1];
            } else {
                layoutParams2.topToTop = id;
            }
            if (i2 < this.f - 1) {
                layoutParams2.bottomToTop = this.t[i2 + 1];
            } else {
                layoutParams2.bottomToBottom = id;
            }
            if (i2 > 0) {
                ((ViewGroup.MarginLayoutParams) layoutParams2).topMargin = (int) this.n;
            }
            this.d[i2].setLayoutParams(layoutParams2);
            i2++;
        }
        while (i < iMax) {
            ConstraintLayout.LayoutParams layoutParams3 = (ConstraintLayout.LayoutParams) this.d[i].getLayoutParams();
            g(this.d[i]);
            layoutParams3.topToTop = id;
            layoutParams3.bottomToBottom = id;
            this.d[i].setLayoutParams(layoutParams3);
            i++;
        }
    }

    public String getColumnWeights() {
        return this.m;
    }

    public int getColumns() {
        return this.i;
    }

    public float getHorizontalGaps() {
        return this.n;
    }

    public int getOrientation() {
        return this.p;
    }

    public String getRowWeights() {
        return this.l;
    }

    public int getRows() {
        return this.g;
    }

    public String getSkips() {
        return this.k;
    }

    public String getSpans() {
        return this.j;
    }

    public float getVerticalGaps() {
        return this.o;
    }

    public final void h(View view, int i, int i2, int i3, int i4) {
        ConstraintLayout.LayoutParams layoutParams = (ConstraintLayout.LayoutParams) view.getLayoutParams();
        int[] iArr = this.t;
        layoutParams.leftToLeft = iArr[i2];
        layoutParams.topToTop = iArr[i];
        layoutParams.rightToRight = iArr[(i2 + i4) - 1];
        layoutParams.bottomToBottom = iArr[(i + i3) - 1];
        view.setLayoutParams(layoutParams);
    }

    public final void i(boolean z) {
        int[][] iArrO;
        int[][] iArrO2;
        if (this.e == null || this.f < 1 || this.h < 1) {
            return;
        }
        HashSet hashSet = this.s;
        if (z) {
            for (int i = 0; i < this.r.length; i++) {
                int i2 = 0;
                while (true) {
                    boolean[][] zArr = this.r;
                    if (i2 < zArr[0].length) {
                        zArr[i][i2] = true;
                        i2++;
                    }
                }
            }
            hashSet.clear();
        }
        this.q = 0;
        int iMax = Math.max(this.f, this.h);
        View[] viewArr = this.d;
        if (viewArr == null) {
            this.d = new View[iMax];
            int i3 = 0;
            while (true) {
                View[] viewArr2 = this.d;
                if (i3 >= viewArr2.length) {
                    break;
                }
                viewArr2[i3] = n();
                i3++;
            }
        } else if (iMax != viewArr.length) {
            View[] viewArr3 = new View[iMax];
            for (int i4 = 0; i4 < iMax; i4++) {
                View[] viewArr4 = this.d;
                if (i4 < viewArr4.length) {
                    viewArr3[i4] = viewArr4[i4];
                } else {
                    viewArr3[i4] = n();
                }
            }
            int i5 = iMax;
            while (true) {
                View[] viewArr5 = this.d;
                if (i5 >= viewArr5.length) {
                    break;
                }
                this.e.removeView(viewArr5[i5]);
                i5++;
            }
            this.d = viewArr3;
        }
        this.t = new int[iMax];
        int i6 = 0;
        while (true) {
            View[] viewArr6 = this.d;
            if (i6 >= viewArr6.length) {
                break;
            }
            this.t[i6] = viewArr6[i6].getId();
            i6++;
        }
        setBoxViewVerticalChains();
        setBoxViewHorizontalChains();
        String str = this.k;
        if (str != null && !str.trim().isEmpty() && (iArrO2 = o(this.k)) != null) {
            for (int i7 = 0; i7 < iArrO2.length; i7++) {
                int iK = k(iArrO2[i7][0]);
                int iJ = j(iArrO2[i7][0]);
                int[] iArr = iArrO2[i7];
                if (!m(iK, iJ, iArr[1], iArr[2])) {
                    break;
                }
            }
        }
        String str2 = this.j;
        if (str2 != null && !str2.trim().isEmpty() && (iArrO = o(this.j)) != null) {
            int[] iArr2 = this.mIds;
            View[] views = getViews(this.e);
            for (int i8 = 0; i8 < iArrO.length; i8++) {
                int iK2 = k(iArrO[i8][0]);
                int iJ2 = j(iArrO[i8][0]);
                int[] iArr3 = iArrO[i8];
                if (!m(iK2, iJ2, iArr3[1], iArr3[2])) {
                    break;
                }
                View view = views[i8];
                int[] iArr4 = iArrO[i8];
                h(view, iK2, iJ2, iArr4[1], iArr4[2]);
                hashSet.add(Integer.valueOf(iArr2[i8]));
            }
        }
        View[] views2 = getViews(this.e);
        for (int i9 = 0; i9 < this.mCount; i9++) {
            if (!hashSet.contains(Integer.valueOf(this.mIds[i9]))) {
                int nextPosition = getNextPosition();
                int iK3 = k(nextPosition);
                int iJ3 = j(nextPosition);
                if (nextPosition == -1) {
                    return;
                } else {
                    h(views2[i9], iK3, iJ3, 1, 1);
                }
            }
        }
    }

    @Override // androidx.constraintlayout.widget.VirtualLayout, androidx.constraintlayout.widget.ConstraintHelper
    public final void init(AttributeSet attributeSet) {
        super.init(attributeSet);
        this.mUseViewMeasure = true;
        if (attributeSet != null) {
            TypedArray typedArrayObtainStyledAttributes = getContext().obtainStyledAttributes(attributeSet, gi1.Grid);
            int indexCount = typedArrayObtainStyledAttributes.getIndexCount();
            for (int i = 0; i < indexCount; i++) {
                int index = typedArrayObtainStyledAttributes.getIndex(i);
                if (index == gi1.Grid_grid_rows) {
                    this.g = typedArrayObtainStyledAttributes.getInteger(index, 0);
                } else if (index == gi1.Grid_grid_columns) {
                    this.i = typedArrayObtainStyledAttributes.getInteger(index, 0);
                } else if (index == gi1.Grid_grid_spans) {
                    this.j = typedArrayObtainStyledAttributes.getString(index);
                } else if (index == gi1.Grid_grid_skips) {
                    this.k = typedArrayObtainStyledAttributes.getString(index);
                } else if (index == gi1.Grid_grid_rowWeights) {
                    this.l = typedArrayObtainStyledAttributes.getString(index);
                } else if (index == gi1.Grid_grid_columnWeights) {
                    this.m = typedArrayObtainStyledAttributes.getString(index);
                } else if (index == gi1.Grid_grid_orientation) {
                    this.p = typedArrayObtainStyledAttributes.getInt(index, 0);
                } else if (index == gi1.Grid_grid_horizontalGaps) {
                    this.n = typedArrayObtainStyledAttributes.getDimension(index, qf.HUE_RED);
                } else if (index == gi1.Grid_grid_verticalGaps) {
                    this.o = typedArrayObtainStyledAttributes.getDimension(index, qf.HUE_RED);
                } else if (index == gi1.Grid_grid_validateInputs) {
                    typedArrayObtainStyledAttributes.getBoolean(index, false);
                } else if (index == gi1.Grid_grid_useRtl) {
                    typedArrayObtainStyledAttributes.getBoolean(index, false);
                }
            }
            q();
            l();
            typedArrayObtainStyledAttributes.recycle();
        }
    }

    public final int j(int i) {
        return this.p == 1 ? i / this.f : i % this.h;
    }

    public final int k(int i) {
        return this.p == 1 ? i % this.f : i / this.h;
    }

    public final void l() {
        boolean[][] zArr = (boolean[][]) Array.newInstance((Class<?>) Boolean.TYPE, this.f, this.h);
        this.r = zArr;
        for (boolean[] zArr2 : zArr) {
            Arrays.fill(zArr2, true);
        }
    }

    public final boolean m(int i, int i2, int i3, int i4) {
        for (int i5 = i; i5 < i + i3; i5++) {
            for (int i6 = i2; i6 < i2 + i4; i6++) {
                boolean[][] zArr = this.r;
                if (i5 < zArr.length && i6 < zArr[0].length) {
                    boolean[] zArr2 = zArr[i5];
                    if (zArr2[i6]) {
                        zArr2[i6] = false;
                    }
                }
                return false;
            }
        }
        return true;
    }

    public final View n() {
        View view = new View(getContext());
        view.setId(View.generateViewId());
        view.setVisibility(4);
        this.e.addView(view, new ConstraintLayout.LayoutParams(0, 0));
        return view;
    }

    @Override // androidx.constraintlayout.widget.VirtualLayout, androidx.constraintlayout.widget.ConstraintHelper, android.view.View
    public final void onAttachedToWindow() {
        super.onAttachedToWindow();
        this.e = (ConstraintLayout) getParent();
        i(false);
    }

    @Override // androidx.constraintlayout.widget.ConstraintHelper, android.view.View
    public final void onDraw(Canvas canvas) {
        super.onDraw(canvas);
        if (isInEditMode()) {
            Paint paint = new Paint();
            paint.setColor(oz1.CATEGORY_MASK);
            paint.setStyle(Paint.Style.STROKE);
            int top = getTop();
            int left = getLeft();
            int bottom = getBottom();
            int right = getRight();
            View[] viewArr = this.d;
            int length = viewArr.length;
            int i = 0;
            while (i < length) {
                View view = viewArr[i];
                int left2 = view.getLeft() - left;
                int top2 = view.getTop() - top;
                int right2 = view.getRight() - left;
                int bottom2 = view.getBottom() - top;
                Canvas canvas2 = canvas;
                canvas2.drawRect(left2, qf.HUE_RED, right2, bottom - top, paint);
                canvas2.drawRect(qf.HUE_RED, top2, right - left, bottom2, paint);
                i++;
                canvas = canvas2;
            }
        }
    }

    public final void q() {
        int i;
        int i2 = this.g;
        if (i2 != 0 && (i = this.i) != 0) {
            this.f = i2;
            this.h = i;
            return;
        }
        int i3 = this.i;
        if (i3 > 0) {
            this.h = i3;
            this.f = ((this.mCount + i3) - 1) / i3;
        } else if (i2 > 0) {
            this.f = i2;
            this.h = ((this.mCount + i2) - 1) / i2;
        } else {
            int iSqrt = (int) (Math.sqrt(this.mCount) + 1.5d);
            this.f = iSqrt;
            this.h = ((this.mCount + iSqrt) - 1) / iSqrt;
        }
    }

    public void setColumnWeights(String str) {
        String str2 = this.m;
        if (str2 == null || !str2.equals(str)) {
            this.m = str;
            i(true);
            invalidate();
        }
    }

    public void setColumns(int i) {
        if (i <= 50 && this.i != i) {
            this.i = i;
            q();
            l();
            i(false);
            invalidate();
        }
    }

    public void setHorizontalGaps(float f) {
        if (f >= qf.HUE_RED && this.n != f) {
            this.n = f;
            i(true);
            invalidate();
        }
    }

    public void setOrientation(int i) {
        if ((i == 0 || i == 1) && this.p != i) {
            this.p = i;
            i(true);
            invalidate();
        }
    }

    public void setRowWeights(String str) {
        String str2 = this.l;
        if (str2 == null || !str2.equals(str)) {
            this.l = str;
            i(true);
            invalidate();
        }
    }

    public void setRows(int i) {
        if (i <= 50 && this.g != i) {
            this.g = i;
            q();
            l();
            i(false);
            invalidate();
        }
    }

    public void setSkips(String str) {
        String str2 = this.k;
        if (str2 == null || !str2.equals(str)) {
            this.k = str;
            i(true);
            invalidate();
        }
    }

    public void setSpans(CharSequence charSequence) {
        String str = this.j;
        if (str == null || !str.contentEquals(charSequence)) {
            this.j = charSequence.toString();
            i(true);
            invalidate();
        }
    }

    public void setVerticalGaps(float f) {
        if (f >= qf.HUE_RED && this.o != f) {
            this.o = f;
            i(true);
            invalidate();
        }
    }

    public Grid(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.q = 0;
        this.s = new HashSet();
    }

    public Grid(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        this.q = 0;
        this.s = new HashSet();
    }
}
