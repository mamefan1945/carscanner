package androidx.constraintlayout.core.utils;

import androidx.constraintlayout.core.LinearSystem;
import androidx.constraintlayout.core.widgets.ConstraintAnchor;
import androidx.constraintlayout.core.widgets.ConstraintWidget;
import androidx.constraintlayout.core.widgets.ConstraintWidgetContainer;
import androidx.constraintlayout.core.widgets.VirtualLayout;
import defpackage.kb0;
import defpackage.qf;
import java.lang.reflect.Array;
import java.util.Arrays;
import java.util.HashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class GridCore extends VirtualLayout {
    public static final int HORIZONTAL = 0;
    public static final int SPANS_RESPECT_WIDGET_ORDER = 2;
    public static final int SUB_GRID_BY_COL_ROW = 1;
    public static final int VERTICAL = 1;
    public ConstraintWidgetContainer T;
    public ConstraintWidget[] U;
    public int W;
    public int X;
    public int Y;
    public int Z;
    public float a0;
    public float b0;
    public String c0;
    public String d0;
    public String e0;
    public String f0;
    public int g0;
    public boolean[][] i0;
    public int[][] k0;
    public int l0;
    public int[][] m0;
    public boolean V = false;
    public int h0 = 0;
    public final HashSet j0 = new HashSet();
    public int n0 = 0;

    public GridCore(int i, int i2) {
        this.X = i;
        this.Z = i2;
        if (i > 50) {
            this.X = 3;
        }
        if (i2 > 50) {
            this.Z = 3;
        }
        t();
        o();
    }

    public static void i(ConstraintWidget constraintWidget) {
        constraintWidget.setVerticalWeight(-1.0f);
        constraintWidget.mTop.reset();
        constraintWidget.mBottom.reset();
        constraintWidget.mBaseline.reset();
    }

    public static float[] s(int i, String str) {
        if (str == null || str.trim().isEmpty()) {
            return null;
        }
        String[] strArrSplit = str.split(",");
        float[] fArr = new float[i];
        for (int i2 = 0; i2 < i; i2++) {
            if (i2 < strArrSplit.length) {
                try {
                    fArr[i2] = Float.parseFloat(strArrSplit[i2]);
                } catch (Exception e) {
                    System.err.println("Error parsing `" + strArrSplit[i2] + "`: " + e.getMessage());
                    fArr[i2] = 1.0f;
                }
            } else {
                fArr[i2] = 1.0f;
            }
        }
        return fArr;
    }

    /* JADX WARN: Code duplicated, block: B:51:0x0159  */
    /* JADX WARN: Code duplicated, block: B:77:0x01d0  */
    @Override // androidx.constraintlayout.core.widgets.ConstraintWidget
    public final void addToSolver(LinearSystem linearSystem, boolean z) {
        int i;
        int i2;
        GridCore gridCore;
        int[][] iArr;
        int i3;
        super.addToSolver(linearSystem, z);
        int iMax = Math.max(this.W, this.Y);
        ConstraintWidget constraintWidget = this.U[0];
        float[] fArrS = s(this.W, this.c0);
        if (this.W == 1) {
            i(constraintWidget);
            constraintWidget.mTop.connect(this.mTop, 0);
            constraintWidget.mBottom.connect(this.mBottom, 0);
        } else {
            int i4 = 0;
            while (true) {
                i = this.W;
                if (i4 >= i) {
                    break;
                }
                ConstraintWidget constraintWidget2 = this.U[i4];
                i(constraintWidget2);
                if (fArrS != null) {
                    constraintWidget2.setVerticalWeight(fArrS[i4]);
                }
                ConstraintAnchor constraintAnchor = constraintWidget2.mTop;
                if (i4 > 0) {
                    constraintAnchor.connect(this.U[i4 - 1].mBottom, 0);
                } else {
                    constraintAnchor.connect(this.mTop, 0);
                }
                int i5 = this.W - 1;
                ConstraintAnchor constraintAnchor2 = constraintWidget2.mBottom;
                if (i4 < i5) {
                    constraintAnchor2.connect(this.U[i4 + 1].mTop, 0);
                } else {
                    constraintAnchor2.connect(this.mBottom, 0);
                }
                if (i4 > 0) {
                    constraintWidget2.mTop.mMargin = (int) this.b0;
                }
                i4++;
            }
            while (i < iMax) {
                ConstraintWidget constraintWidget3 = this.U[i];
                i(constraintWidget3);
                constraintWidget3.mTop.connect(this.mTop, 0);
                constraintWidget3.mBottom.connect(this.mBottom, 0);
                i++;
            }
        }
        int iMax2 = Math.max(this.W, this.Y);
        ConstraintWidget constraintWidget4 = this.U[0];
        float[] fArrS2 = s(this.Y, this.d0);
        if (this.Y == 1) {
            constraintWidget4.setHorizontalWeight(-1.0f);
            constraintWidget4.mLeft.reset();
            constraintWidget4.mRight.reset();
            constraintWidget4.mLeft.connect(this.mLeft, 0);
            constraintWidget4.mRight.connect(this.mRight, 0);
        } else {
            int i6 = 0;
            while (true) {
                i2 = this.Y;
                if (i6 >= i2) {
                    break;
                }
                ConstraintWidget constraintWidget5 = this.U[i6];
                constraintWidget5.setHorizontalWeight(-1.0f);
                constraintWidget5.mLeft.reset();
                constraintWidget5.mRight.reset();
                if (fArrS2 != null) {
                    constraintWidget5.setHorizontalWeight(fArrS2[i6]);
                }
                ConstraintAnchor constraintAnchor3 = constraintWidget5.mLeft;
                if (i6 > 0) {
                    constraintAnchor3.connect(this.U[i6 - 1].mRight, 0);
                } else {
                    constraintAnchor3.connect(this.mLeft, 0);
                }
                int i7 = this.Y - 1;
                ConstraintAnchor constraintAnchor4 = constraintWidget5.mRight;
                if (i6 < i7) {
                    constraintAnchor4.connect(this.U[i6 + 1].mLeft, 0);
                } else {
                    constraintAnchor4.connect(this.mRight, 0);
                }
                if (i6 > 0) {
                    constraintWidget5.mLeft.mMargin = (int) this.a0;
                }
                i6++;
            }
            while (i2 < iMax2) {
                ConstraintWidget constraintWidget6 = this.U[i2];
                constraintWidget6.setHorizontalWeight(-1.0f);
                constraintWidget6.mLeft.reset();
                constraintWidget6.mRight.reset();
                constraintWidget6.mLeft.connect(this.mLeft, 0);
                constraintWidget6.mRight.connect(this.mRight, 0);
                i2++;
            }
        }
        int i8 = 0;
        while (i8 < this.mWidgetsCount) {
            if (this.j0.contains(this.mWidgets[i8].stringId)) {
                gridCore = this;
            } else {
                boolean z2 = false;
                int i9 = 0;
                while (!z2) {
                    i9 = this.h0;
                    if (i9 >= this.W * this.Y) {
                        i9 = -1;
                        break;
                    }
                    int iL = this.l(i9);
                    int iK = this.k(this.h0);
                    boolean[] zArr = this.i0[iL];
                    if (zArr[iK]) {
                        zArr[iK] = false;
                        z2 = true;
                    }
                    this.h0++;
                }
                int iL2 = this.l(i9);
                int iK2 = this.k(i9);
                if (i9 == -1) {
                    return;
                }
                if ((this.l0 & 2) <= 0 || (iArr = this.m0) == null || (i3 = this.n0) >= iArr.length) {
                    gridCore = this;
                    gridCore.j(gridCore.mWidgets[i8], iL2, iK2, 1, 1);
                } else {
                    int[] iArr2 = iArr[i3];
                    if (iArr2[0] == i9) {
                        this.i0[iL2][iK2] = true;
                        if (this.q(iL2, iK2, iArr2[1], iArr2[2])) {
                            ConstraintWidget constraintWidget7 = this.mWidgets[i8];
                            int[] iArr3 = this.m0[this.n0];
                            gridCore = this;
                            gridCore.j(constraintWidget7, iL2, iK2, iArr3[1], iArr3[2]);
                            gridCore.n0++;
                        } else {
                            gridCore = this;
                        }
                    } else {
                        gridCore = this;
                        gridCore.j(gridCore.mWidgets[i8], iL2, iK2, 1, 1);
                    }
                }
            }
            i8++;
            this = gridCore;
        }
    }

    public String getColumnWeights() {
        return this.d0;
    }

    public ConstraintWidgetContainer getContainer() {
        return this.T;
    }

    public int getFlags() {
        return this.l0;
    }

    public float getHorizontalGaps() {
        return this.a0;
    }

    public int getOrientation() {
        return this.g0;
    }

    public String getRowWeights() {
        return this.c0;
    }

    public float getVerticalGaps() {
        return this.b0;
    }

    public final void j(ConstraintWidget constraintWidget, int i, int i2, int i3, int i4) {
        constraintWidget.mLeft.connect(this.U[i2].mLeft, 0);
        constraintWidget.mTop.connect(this.U[i].mTop, 0);
        constraintWidget.mRight.connect(this.U[(i2 + i4) - 1].mRight, 0);
        constraintWidget.mBottom.connect(this.U[(i + i3) - 1].mBottom, 0);
    }

    public final int k(int i) {
        return this.g0 == 1 ? i / this.W : i % this.Y;
    }

    public final int l(int i) {
        return this.g0 == 1 ? i % this.W : i / this.Y;
    }

    public final void m(int[][] iArr) {
        for (int[] iArr2 : iArr) {
            if (!q(l(iArr2[0]), k(iArr2[0]), iArr2[1], iArr2[2])) {
                return;
            }
        }
    }

    @Override // androidx.constraintlayout.core.widgets.VirtualLayout
    public final void measure(int i, int i2, int i3, int i4) {
        int[][] iArrR;
        super.measure(i, i2, i3, i4);
        this.T = (ConstraintWidgetContainer) getParent();
        if (this.W >= 1 && this.Y >= 1) {
            this.h0 = 0;
            String str = this.f0;
            if (str != null && !str.trim().isEmpty() && (iArrR = r(this.f0, false)) != null) {
                m(iArrR);
            }
            String str2 = this.e0;
            if (str2 != null && !str2.trim().isEmpty()) {
                this.m0 = r(this.e0, true);
            }
            int iMax = Math.max(this.W, this.Y);
            ConstraintWidget[] constraintWidgetArr = this.U;
            if (constraintWidgetArr == null) {
                this.U = new ConstraintWidget[iMax];
                int i5 = 0;
                while (true) {
                    ConstraintWidget[] constraintWidgetArr2 = this.U;
                    if (i5 >= constraintWidgetArr2.length) {
                        break;
                    }
                    ConstraintWidget constraintWidget = new ConstraintWidget();
                    ConstraintWidget.DimensionBehaviour[] dimensionBehaviourArr = constraintWidget.mListDimensionBehaviors;
                    ConstraintWidget.DimensionBehaviour dimensionBehaviour = ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT;
                    dimensionBehaviourArr[0] = dimensionBehaviour;
                    dimensionBehaviourArr[1] = dimensionBehaviour;
                    constraintWidget.stringId = String.valueOf(constraintWidget.hashCode());
                    constraintWidgetArr2[i5] = constraintWidget;
                    i5++;
                }
            } else if (iMax != constraintWidgetArr.length) {
                ConstraintWidget[] constraintWidgetArr3 = new ConstraintWidget[iMax];
                for (int i6 = 0; i6 < iMax; i6++) {
                    ConstraintWidget[] constraintWidgetArr4 = this.U;
                    if (i6 < constraintWidgetArr4.length) {
                        constraintWidgetArr3[i6] = constraintWidgetArr4[i6];
                    } else {
                        ConstraintWidget constraintWidget2 = new ConstraintWidget();
                        ConstraintWidget.DimensionBehaviour[] dimensionBehaviourArr2 = constraintWidget2.mListDimensionBehaviors;
                        ConstraintWidget.DimensionBehaviour dimensionBehaviour2 = ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT;
                        dimensionBehaviourArr2[0] = dimensionBehaviour2;
                        dimensionBehaviourArr2[1] = dimensionBehaviour2;
                        constraintWidget2.stringId = String.valueOf(constraintWidget2.hashCode());
                        constraintWidgetArr3[i6] = constraintWidget2;
                    }
                }
                while (true) {
                    ConstraintWidget[] constraintWidgetArr5 = this.U;
                    if (iMax >= constraintWidgetArr5.length) {
                        break;
                    }
                    this.T.remove(constraintWidgetArr5[iMax]);
                    iMax++;
                }
                this.U = constraintWidgetArr3;
            }
            int[][] iArr = this.m0;
            if (iArr != null) {
                n(iArr);
            }
        }
        this.T.add(this.U);
    }

    public final void n(int[][] iArr) {
        if ((this.l0 & 2) > 0) {
            return;
        }
        int i = 0;
        while (i < iArr.length) {
            int iL = this.l(iArr[i][0]);
            int iK = this.k(iArr[i][0]);
            int[] iArr2 = iArr[i];
            if (!this.q(iL, iK, iArr2[1], iArr2[2])) {
                return;
            }
            ConstraintWidget constraintWidget = this.mWidgets[i];
            int[] iArr3 = iArr[i];
            GridCore gridCore = this;
            gridCore.j(constraintWidget, iL, iK, iArr3[1], iArr3[2]);
            gridCore.j0.add(gridCore.mWidgets[i].stringId);
            i++;
            this = gridCore;
        }
    }

    public final void o() {
        int[][] iArrR;
        int[][] iArrR2;
        boolean[][] zArr;
        int[][] iArr = this.k0;
        boolean z = iArr != null && iArr.length == this.mWidgetsCount && (zArr = this.i0) != null && zArr.length == this.W && zArr[0].length == this.Y;
        if (!z) {
            p();
        }
        if (z) {
            for (int i = 0; i < this.i0.length; i++) {
                int i2 = 0;
                while (true) {
                    boolean[][] zArr2 = this.i0;
                    if (i2 < zArr2[0].length) {
                        zArr2[i][i2] = true;
                        i2++;
                    }
                }
            }
            for (int i3 = 0; i3 < this.k0.length; i3++) {
                int i4 = 0;
                while (true) {
                    int[][] iArr2 = this.k0;
                    if (i4 < iArr2[0].length) {
                        iArr2[i3][i4] = -1;
                        i4++;
                    }
                }
            }
        }
        this.h0 = 0;
        String str = this.f0;
        if (str != null && !str.trim().isEmpty() && (iArrR2 = r(this.f0, false)) != null) {
            m(iArrR2);
        }
        String str2 = this.e0;
        if (str2 == null || str2.trim().isEmpty() || (iArrR = r(this.e0, true)) == null) {
            return;
        }
        n(iArrR);
    }

    public final void p() {
        boolean[][] zArr = (boolean[][]) Array.newInstance((Class<?>) Boolean.TYPE, this.W, this.Y);
        this.i0 = zArr;
        for (boolean[] zArr2 : zArr) {
            Arrays.fill(zArr2, true);
        }
        int i = this.mWidgetsCount;
        if (i > 0) {
            int[][] iArr = (int[][]) Array.newInstance((Class<?>) Integer.TYPE, i, 4);
            this.k0 = iArr;
            for (int[] iArr2 : iArr) {
                Arrays.fill(iArr2, -1);
            }
        }
    }

    public final boolean q(int i, int i2, int i3, int i4) {
        for (int i5 = i; i5 < i + i3; i5++) {
            for (int i6 = i2; i6 < i2 + i4; i6++) {
                boolean[][] zArr = this.i0;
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

    public final int[][] r(String str, boolean z) {
        try {
            String[] strArrSplit = str.split(",");
            Arrays.sort(strArrSplit, new kb0((byte) 1));
            int[][] iArr = (int[][]) Array.newInstance((Class<?>) Integer.TYPE, strArrSplit.length, 3);
            if (this.W != 1 && this.Y != 1) {
                for (int i = 0; i < strArrSplit.length; i++) {
                    String[] strArrSplit2 = strArrSplit[i].trim().split(":");
                    String[] strArrSplit3 = strArrSplit2[1].split("x");
                    iArr[i][0] = Integer.parseInt(strArrSplit2[0]);
                    if ((this.l0 & 1) > 0) {
                        iArr[i][1] = Integer.parseInt(strArrSplit3[1]);
                        iArr[i][2] = Integer.parseInt(strArrSplit3[0]);
                    } else {
                        iArr[i][1] = Integer.parseInt(strArrSplit3[0]);
                        iArr[i][2] = Integer.parseInt(strArrSplit3[1]);
                    }
                }
                return iArr;
            }
            int i2 = 0;
            int i3 = 0;
            for (int i4 = 0; i4 < strArrSplit.length; i4++) {
                String[] strArrSplit4 = strArrSplit[i4].trim().split(":");
                iArr[i4][0] = Integer.parseInt(strArrSplit4[0]);
                int[] iArr2 = iArr[i4];
                iArr2[1] = 1;
                iArr2[2] = 1;
                if (this.Y == 1) {
                    iArr2[1] = Integer.parseInt(strArrSplit4[1]);
                    i2 += iArr[i4][1];
                    if (z) {
                        i2--;
                    }
                }
                if (this.W == 1) {
                    iArr[i4][2] = Integer.parseInt(strArrSplit4[1]);
                    i3 += iArr[i4][2];
                    if (z) {
                        i3--;
                    }
                }
            }
            if (i2 != 0 && !this.V) {
                setRows(this.W + i2);
            }
            if (i3 != 0 && !this.V) {
                setColumns(this.Y + i3);
            }
            this.V = true;
            return iArr;
        } catch (Exception unused) {
            return null;
        }
    }

    public void setColumnWeights(String str) {
        String str2 = this.d0;
        if (str2 == null || !str2.equals(str)) {
            this.d0 = str;
        }
    }

    public void setColumns(int i) {
        if (i <= 50 && this.Z != i) {
            this.Z = i;
            t();
            p();
        }
    }

    public void setContainer(ConstraintWidgetContainer constraintWidgetContainer) {
        this.T = constraintWidgetContainer;
    }

    public void setFlags(int i) {
        this.l0 = i;
    }

    public void setHorizontalGaps(float f) {
        if (f >= qf.HUE_RED && this.a0 != f) {
            this.a0 = f;
        }
    }

    public void setOrientation(int i) {
        if ((i == 0 || i == 1) && this.g0 != i) {
            this.g0 = i;
        }
    }

    public void setRowWeights(String str) {
        String str2 = this.c0;
        if (str2 == null || !str2.equals(str)) {
            this.c0 = str;
        }
    }

    public void setRows(int i) {
        if (i <= 50 && this.X != i) {
            this.X = i;
            t();
            p();
        }
    }

    public void setSkips(String str) {
        String str2 = this.f0;
        if (str2 == null || !str2.equals(str)) {
            this.V = false;
            this.f0 = str;
        }
    }

    public void setSpans(CharSequence charSequence) {
        String str = this.e0;
        if (str == null || !str.equals(charSequence.toString())) {
            this.V = false;
            this.e0 = charSequence.toString();
        }
    }

    public void setVerticalGaps(float f) {
        if (f >= qf.HUE_RED && this.b0 != f) {
            this.b0 = f;
        }
    }

    public final void t() {
        int i;
        int i2 = this.X;
        if (i2 != 0 && (i = this.Z) != 0) {
            this.W = i2;
            this.Y = i;
            return;
        }
        int i3 = this.Z;
        if (i3 > 0) {
            this.Y = i3;
            this.W = ((this.mWidgetsCount + i3) - 1) / i3;
        } else if (i2 > 0) {
            this.W = i2;
            this.Y = ((this.mWidgetsCount + i2) - 1) / i2;
        } else {
            int iSqrt = (int) (Math.sqrt(this.mWidgetsCount) + 1.5d);
            this.W = iSqrt;
            this.Y = ((this.mWidgetsCount + iSqrt) - 1) / iSqrt;
        }
    }

    public GridCore() {
        t();
        o();
    }
}
