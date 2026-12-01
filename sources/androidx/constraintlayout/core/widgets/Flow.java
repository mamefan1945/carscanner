package androidx.constraintlayout.core.widgets;

import androidx.constraintlayout.core.LinearSystem;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Flow extends VirtualLayout {
    public static final int HORIZONTAL_ALIGN_CENTER = 2;
    public static final int HORIZONTAL_ALIGN_END = 1;
    public static final int HORIZONTAL_ALIGN_START = 0;
    public static final int VERTICAL_ALIGN_BASELINE = 3;
    public static final int VERTICAL_ALIGN_BOTTOM = 1;
    public static final int VERTICAL_ALIGN_CENTER = 2;
    public static final int VERTICAL_ALIGN_TOP = 0;
    public static final int WRAP_ALIGNED = 2;
    public static final int WRAP_CHAIN = 1;
    public static final int WRAP_CHAIN_NEW = 3;
    public static final int WRAP_NONE = 0;
    public ConstraintWidget[] q0;
    public int T = -1;
    public int U = -1;
    public int V = -1;
    public int W = -1;
    public int X = -1;
    public int Y = -1;
    public float Z = 0.5f;
    public float a0 = 0.5f;
    public float b0 = 0.5f;
    public float c0 = 0.5f;
    public float d0 = 0.5f;
    public float e0 = 0.5f;
    public int f0 = 0;
    public int g0 = 0;
    public int h0 = 2;
    public int i0 = 2;
    public int j0 = 0;
    public int k0 = -1;
    public int l0 = 0;
    public final ArrayList m0 = new ArrayList();
    public ConstraintWidget[] n0 = null;
    public ConstraintWidget[] o0 = null;
    public int[] p0 = null;
    public int r0 = 0;

    @Override // androidx.constraintlayout.core.widgets.ConstraintWidget
    public final void addToSolver(LinearSystem linearSystem, boolean z) {
        ConstraintWidget constraintWidget;
        float f;
        int i;
        super.addToSolver(linearSystem, z);
        boolean z2 = getParent() != null && ((ConstraintWidgetContainer) getParent()).isRtl();
        int i2 = this.j0;
        ArrayList arrayList = this.m0;
        if (i2 != 0) {
            if (i2 == 1) {
                int size = arrayList.size();
                int i3 = 0;
                while (i3 < size) {
                    ((b) arrayList.get(i3)).b(i3, z2, i3 == size + (-1));
                    i3++;
                }
            } else if (i2 != 2) {
                if (i2 == 3) {
                    int size2 = arrayList.size();
                    int i4 = 0;
                    while (i4 < size2) {
                        ((b) arrayList.get(i4)).b(i4, z2, i4 == size2 + (-1));
                        i4++;
                    }
                }
            } else if (this.p0 != null && this.o0 != null && this.n0 != null) {
                for (int i5 = 0; i5 < this.r0; i5++) {
                    this.q0[i5].resetAnchors();
                }
                int[] iArr = this.p0;
                int i6 = iArr[0];
                int i7 = iArr[1];
                float f2 = this.Z;
                ConstraintWidget constraintWidget2 = null;
                int i8 = 0;
                while (i8 < i6) {
                    if (z2) {
                        i = (i6 - i8) - 1;
                        f = 1.0f - this.Z;
                    } else {
                        f = f2;
                        i = i8;
                    }
                    ConstraintWidget constraintWidget3 = this.o0[i];
                    if (constraintWidget3 != null && constraintWidget3.getVisibility() != 8) {
                        if (i8 == 0) {
                            constraintWidget3.connect(constraintWidget3.mLeft, this.mLeft, getPaddingLeft());
                            constraintWidget3.setHorizontalChainStyle(this.T);
                            constraintWidget3.setHorizontalBiasPercent(f);
                        }
                        if (i8 == i6 - 1) {
                            constraintWidget3.connect(constraintWidget3.mRight, this.mRight, getPaddingRight());
                        }
                        if (i8 > 0 && constraintWidget2 != null) {
                            constraintWidget3.connect(constraintWidget3.mLeft, constraintWidget2.mRight, this.f0);
                            constraintWidget2.connect(constraintWidget2.mRight, constraintWidget3.mLeft, 0);
                        }
                        constraintWidget2 = constraintWidget3;
                    }
                    i8++;
                    f2 = f;
                }
                for (int i9 = 0; i9 < i7; i9++) {
                    ConstraintWidget constraintWidget4 = this.n0[i9];
                    if (constraintWidget4 != null && constraintWidget4.getVisibility() != 8) {
                        if (i9 == 0) {
                            constraintWidget4.connect(constraintWidget4.mTop, this.mTop, getPaddingTop());
                            constraintWidget4.setVerticalChainStyle(this.U);
                            constraintWidget4.setVerticalBiasPercent(this.a0);
                        }
                        if (i9 == i7 - 1) {
                            constraintWidget4.connect(constraintWidget4.mBottom, this.mBottom, getPaddingBottom());
                        }
                        if (i9 > 0 && constraintWidget2 != null) {
                            constraintWidget4.connect(constraintWidget4.mTop, constraintWidget2.mBottom, this.g0);
                            constraintWidget2.connect(constraintWidget2.mBottom, constraintWidget4.mTop, 0);
                        }
                        constraintWidget2 = constraintWidget4;
                    }
                }
                for (int i10 = 0; i10 < i6; i10++) {
                    for (int i11 = 0; i11 < i7; i11++) {
                        int i12 = (i11 * i6) + i10;
                        if (this.l0 == 1) {
                            i12 = (i10 * i7) + i11;
                        }
                        ConstraintWidget[] constraintWidgetArr = this.q0;
                        if (i12 < constraintWidgetArr.length && (constraintWidget = constraintWidgetArr[i12]) != null && constraintWidget.getVisibility() != 8) {
                            ConstraintWidget constraintWidget5 = this.o0[i10];
                            ConstraintWidget constraintWidget6 = this.n0[i11];
                            if (constraintWidget != constraintWidget5) {
                                constraintWidget.connect(constraintWidget.mLeft, constraintWidget5.mLeft, 0);
                                constraintWidget.connect(constraintWidget.mRight, constraintWidget5.mRight, 0);
                            }
                            if (constraintWidget != constraintWidget6) {
                                constraintWidget.connect(constraintWidget.mTop, constraintWidget6.mTop, 0);
                                constraintWidget.connect(constraintWidget.mBottom, constraintWidget6.mBottom, 0);
                            }
                        }
                    }
                }
            }
        } else if (arrayList.size() > 0) {
            ((b) arrayList.get(0)).b(0, z2, true);
        }
        needsCallbackFromSolver(false);
    }

    @Override // androidx.constraintlayout.core.widgets.HelperWidget, androidx.constraintlayout.core.widgets.ConstraintWidget
    public final void copy(ConstraintWidget constraintWidget, HashMap map) {
        super.copy(constraintWidget, map);
        Flow flow = (Flow) constraintWidget;
        this.T = flow.T;
        this.U = flow.U;
        this.V = flow.V;
        this.W = flow.W;
        this.X = flow.X;
        this.Y = flow.Y;
        this.Z = flow.Z;
        this.a0 = flow.a0;
        this.b0 = flow.b0;
        this.c0 = flow.c0;
        this.d0 = flow.d0;
        this.e0 = flow.e0;
        this.f0 = flow.f0;
        this.g0 = flow.g0;
        this.h0 = flow.h0;
        this.i0 = flow.i0;
        this.j0 = flow.j0;
        this.k0 = flow.k0;
        this.l0 = flow.l0;
    }

    public float getMaxElementsWrap() {
        return this.k0;
    }

    public final int i(ConstraintWidget constraintWidget, int i) {
        ConstraintWidget constraintWidget2;
        if (constraintWidget == null) {
            return 0;
        }
        if (constraintWidget.getVerticalDimensionBehaviour() == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
            int i2 = constraintWidget.mMatchConstraintDefaultHeight;
            if (i2 == 0) {
                return 0;
            }
            if (i2 == 2) {
                int i3 = (int) (constraintWidget.mMatchConstraintPercentHeight * i);
                if (i3 != constraintWidget.getHeight()) {
                    constraintWidget.setMeasureRequested(true);
                    measure(constraintWidget, constraintWidget.getHorizontalDimensionBehaviour(), constraintWidget.getWidth(), ConstraintWidget.DimensionBehaviour.FIXED, i3);
                }
                return i3;
            }
            constraintWidget2 = constraintWidget;
            if (i2 == 1) {
                return constraintWidget2.getHeight();
            }
            if (i2 == 3) {
                return (int) ((constraintWidget2.getWidth() * constraintWidget2.mDimensionRatio) + 0.5f);
            }
        } else {
            constraintWidget2 = constraintWidget;
        }
        return constraintWidget2.getHeight();
    }

    public final int j(ConstraintWidget constraintWidget, int i) {
        ConstraintWidget constraintWidget2;
        if (constraintWidget == null) {
            return 0;
        }
        if (constraintWidget.getHorizontalDimensionBehaviour() == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
            int i2 = constraintWidget.mMatchConstraintDefaultWidth;
            if (i2 == 0) {
                return 0;
            }
            if (i2 == 2) {
                int i3 = (int) (constraintWidget.mMatchConstraintPercentWidth * i);
                if (i3 != constraintWidget.getWidth()) {
                    constraintWidget.setMeasureRequested(true);
                    measure(constraintWidget, ConstraintWidget.DimensionBehaviour.FIXED, i3, constraintWidget.getVerticalDimensionBehaviour(), constraintWidget.getHeight());
                }
                return i3;
            }
            constraintWidget2 = constraintWidget;
            if (i2 == 1) {
                return constraintWidget2.getWidth();
            }
            if (i2 == 3) {
                return (int) ((constraintWidget2.getHeight() * constraintWidget2.mDimensionRatio) + 0.5f);
            }
        } else {
            constraintWidget2 = constraintWidget;
        }
        return constraintWidget2.getWidth();
    }

    /* JADX WARN: Code duplicated, block: B:257:0x0400  */
    /* JADX WARN: Multi-variable type inference failed */
    @Override // androidx.constraintlayout.core.widgets.VirtualLayout
    public final void measure(int i, int i2, int i3, int i4) {
        int i5;
        int i6;
        int[] iArr;
        int i7;
        int i8;
        int i9;
        b bVar;
        char c;
        int i10;
        int i11;
        ConstraintAnchor constraintAnchor;
        ConstraintAnchor constraintAnchor2;
        int i12;
        int iCeil;
        ConstraintWidget constraintWidget;
        int i13;
        int i14;
        ConstraintAnchor constraintAnchor3;
        ConstraintAnchor constraintAnchor4;
        int i15;
        int i16;
        if (this.mWidgetsCount > 0 && !measureChildren()) {
            setMeasure(0, 0);
            needsCallbackFromSolver(false);
            return;
        }
        int paddingLeft = getPaddingLeft();
        int paddingRight = getPaddingRight();
        int paddingTop = getPaddingTop();
        int paddingBottom = getPaddingBottom();
        int[] iArr2 = new int[2];
        int i17 = (i2 - paddingLeft) - paddingRight;
        int i18 = this.l0;
        if (i18 == 1) {
            i17 = (i4 - paddingTop) - paddingBottom;
        }
        int i19 = i17;
        int i20 = this.T;
        if (i18 == 0) {
            if (i20 == -1) {
                this.T = 0;
            }
            if (this.U == -1) {
                this.U = 0;
            }
        } else {
            if (i20 == -1) {
                this.T = 0;
            }
            if (this.U == -1) {
                this.U = 0;
            }
        }
        ConstraintWidget[] constraintWidgetArr = this.mWidgets;
        int i21 = 0;
        int i22 = 0;
        int i23 = 0;
        while (true) {
            i5 = this.mWidgetsCount;
            if (i21 >= i5) {
                break;
            }
            if (this.mWidgets[i21].getVisibility() == 8) {
                i22++;
            }
            i21++;
        }
        if (i22 > 0) {
            constraintWidgetArr = new ConstraintWidget[i5 - i22];
            int i24 = 0;
            for (int i25 = 0; i25 < this.mWidgetsCount; i25++) {
                ConstraintWidget constraintWidget2 = this.mWidgets[i25];
                if (constraintWidget2.getVisibility() != 8) {
                    constraintWidgetArr[i24] = constraintWidget2;
                    i24++;
                }
            }
            i6 = i24;
        } else {
            i6 = i5;
        }
        ConstraintWidget[] constraintWidgetArr2 = constraintWidgetArr;
        this.q0 = constraintWidgetArr2;
        this.r0 = i6;
        int i26 = this.j0;
        Object obj = null;
        ArrayList arrayList = this.m0;
        if (i26 != 0) {
            if (i26 == 1) {
                iArr = iArr2;
                i7 = paddingLeft;
                i8 = paddingRight;
                i9 = paddingTop;
                int i27 = i6;
                int i28 = this.l0;
                if (i27 != 0) {
                    arrayList.clear();
                    b bVar2 = new b(this, i28, this.mLeft, this.mTop, this.mRight, this.mBottom, i19);
                    arrayList.add(bVar2);
                    if (i28 == 0) {
                        i10 = 0;
                        int i29 = 0;
                        int i30 = 0;
                        while (i30 < i27) {
                            ConstraintWidget constraintWidget3 = constraintWidgetArr2[i30];
                            int iJ = j(constraintWidget3, i19);
                            if (constraintWidget3.getHorizontalDimensionBehaviour() == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
                                i10++;
                            }
                            int i31 = i10;
                            boolean z = (i29 == i19 || (this.f0 + i29) + iJ > i19) && bVar2.b != null;
                            if (!z && i30 > 0 && (i12 = this.k0) > 0 && i30 % i12 == 0) {
                                z = true;
                            }
                            if (z) {
                                bVar2 = new b(this, i28, this.mLeft, this.mTop, this.mRight, this.mBottom, i19);
                                bVar2.n = i30;
                                arrayList.add(bVar2);
                            } else {
                                if (i30 > 0) {
                                    i29 = this.f0 + iJ + i29;
                                }
                                bVar2.a(constraintWidget3);
                                i30++;
                                i10 = i31;
                            }
                            i29 = iJ;
                            bVar2.a(constraintWidget3);
                            i30++;
                            i10 = i31;
                        }
                    } else {
                        i10 = 0;
                        int i32 = 0;
                        int i33 = 0;
                        while (i33 < i27) {
                            ConstraintWidget constraintWidget4 = constraintWidgetArr2[i33];
                            int i34 = i(constraintWidget4, i19);
                            if (constraintWidget4.getVerticalDimensionBehaviour() == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
                                i10++;
                            }
                            int i35 = i10;
                            boolean z2 = (i32 == i19 || (this.g0 + i32) + i34 > i19) && bVar2.b != null;
                            if (!z2 && i33 > 0 && (i11 = this.k0) > 0 && i33 % i11 == 0) {
                                z2 = true;
                            }
                            if (z2) {
                                bVar2 = new b(this, i28, this.mLeft, this.mTop, this.mRight, this.mBottom, i19);
                                bVar2.n = i33;
                                arrayList.add(bVar2);
                            } else {
                                if (i33 > 0) {
                                    i32 = this.g0 + i34 + i32;
                                }
                                bVar2.a(constraintWidget4);
                                i33++;
                                i10 = i35;
                            }
                            i32 = i34;
                            bVar2.a(constraintWidget4);
                            i33++;
                            i10 = i35;
                        }
                    }
                    int size = arrayList.size();
                    ConstraintAnchor constraintAnchor5 = this.mLeft;
                    ConstraintAnchor constraintAnchor6 = this.mTop;
                    ConstraintAnchor constraintAnchor7 = this.mRight;
                    ConstraintAnchor constraintAnchor8 = this.mBottom;
                    int paddingLeft2 = getPaddingLeft();
                    int paddingTop2 = getPaddingTop();
                    int paddingRight2 = getPaddingRight();
                    int paddingBottom2 = getPaddingBottom();
                    ConstraintWidget.DimensionBehaviour horizontalDimensionBehaviour = getHorizontalDimensionBehaviour();
                    int i36 = i10;
                    ConstraintWidget.DimensionBehaviour dimensionBehaviour = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
                    boolean z3 = horizontalDimensionBehaviour == dimensionBehaviour || getVerticalDimensionBehaviour() == dimensionBehaviour;
                    if (i36 > 0 && z3) {
                        for (int i37 = 0; i37 < size; i37++) {
                            b bVar3 = (b) arrayList.get(i37);
                            if (i28 == 0) {
                                bVar3.e(i19 - bVar3.d());
                            } else {
                                bVar3.e(i19 - bVar3.c());
                            }
                        }
                    }
                    ConstraintAnchor constraintAnchor9 = constraintAnchor5;
                    ConstraintAnchor constraintAnchor10 = constraintAnchor6;
                    ConstraintAnchor constraintAnchor11 = constraintAnchor7;
                    ConstraintAnchor constraintAnchor12 = constraintAnchor8;
                    int i38 = paddingLeft2;
                    int i39 = paddingTop2;
                    int paddingRight3 = paddingRight2;
                    int paddingBottom3 = paddingBottom2;
                    int iMax = 0;
                    int i40 = 0;
                    for (int i41 = 0; i41 < size; i41++) {
                        b bVar4 = (b) arrayList.get(i41);
                        if (i28 == 0) {
                            if (i41 < size - 1) {
                                constraintAnchor2 = ((b) arrayList.get(i41 + 1)).b.mTop;
                                paddingBottom3 = 0;
                            } else {
                                constraintAnchor2 = this.mBottom;
                                paddingBottom3 = getPaddingBottom();
                            }
                            constraintAnchor12 = constraintAnchor2;
                            ConstraintAnchor constraintAnchor13 = bVar4.b.mBottom;
                            bVar4.f(i28, constraintAnchor9, constraintAnchor10, constraintAnchor11, constraintAnchor12, i38, i39, paddingRight3, paddingBottom3, i19);
                            iMax = Math.max(iMax, bVar4.d());
                            int iC = bVar4.c() + i40;
                            if (i41 > 0) {
                                iC += this.g0;
                            }
                            i40 = iC;
                            constraintAnchor10 = constraintAnchor13;
                            i39 = 0;
                        } else {
                            if (i41 < size - 1) {
                                constraintAnchor = ((b) arrayList.get(i41 + 1)).b.mLeft;
                                paddingRight3 = 0;
                            } else {
                                constraintAnchor = this.mRight;
                                paddingRight3 = getPaddingRight();
                            }
                            constraintAnchor11 = constraintAnchor;
                            ConstraintAnchor constraintAnchor14 = bVar4.b.mRight;
                            bVar4.f(i28, constraintAnchor9, constraintAnchor10, constraintAnchor11, constraintAnchor12, i38, i39, paddingRight3, paddingBottom3, i19);
                            int iD = bVar4.d() + iMax;
                            int iMax2 = Math.max(i40, bVar4.c());
                            if (i41 > 0) {
                                iD += this.f0;
                            }
                            i40 = iMax2;
                            iMax = iD;
                            constraintAnchor9 = constraintAnchor14;
                            i38 = 0;
                        }
                    }
                    iArr[0] = iMax;
                    iArr[1] = i40;
                }
            } else if (i26 != 2) {
                if (i26 != 3) {
                    iArr = iArr2;
                } else {
                    int i42 = this.l0;
                    if (i6 == 0) {
                        iArr = iArr2;
                    } else {
                        arrayList.clear();
                        int i43 = i6;
                        i7 = paddingLeft;
                        i8 = paddingRight;
                        iArr = iArr2;
                        c = 1;
                        b bVar5 = new b(this, i42, this.mLeft, this.mTop, this.mRight, this.mBottom, i19);
                        arrayList.add(bVar5);
                        if (i42 == 0) {
                            int i44 = 0;
                            int i45 = 0;
                            i13 = 0;
                            int i46 = 0;
                            while (i44 < i43) {
                                i45++;
                                int i47 = paddingTop;
                                ConstraintWidget constraintWidget5 = constraintWidgetArr2[i44];
                                int iJ2 = j(constraintWidget5, i19);
                                int i48 = i42;
                                int i49 = i44;
                                if (constraintWidget5.getHorizontalDimensionBehaviour() == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
                                    i13++;
                                }
                                int i50 = i13;
                                boolean z4 = (i46 == i19 || (this.f0 + i46) + iJ2 > i19) && bVar5.b != null;
                                if (!z4 && i49 > 0 && (i16 = this.k0) > 0 && i45 > i16) {
                                    z4 = true;
                                }
                                if (z4) {
                                    i42 = i48;
                                    i15 = i49;
                                    bVar5 = new b(this, i42, this.mLeft, this.mTop, this.mRight, this.mBottom, i19);
                                    bVar5.n = i15;
                                    arrayList.add(bVar5);
                                    i46 = iJ2;
                                    i45 = 1;
                                } else {
                                    i42 = i48;
                                    i15 = i49;
                                    i46 = i15 > 0 ? this.f0 + iJ2 + i46 : iJ2;
                                }
                                bVar5.a(constraintWidget5);
                                i44 = i15 + 1;
                                i13 = i50;
                                paddingTop = i47;
                            }
                            i9 = paddingTop;
                        } else {
                            i9 = paddingTop;
                            int i51 = 0;
                            int i52 = 0;
                            int i53 = 0;
                            int i54 = 0;
                            while (i54 < i43) {
                                i51++;
                                ConstraintWidget constraintWidget6 = constraintWidgetArr2[i54];
                                int i55 = i(constraintWidget6, i19);
                                int i56 = i42;
                                if (constraintWidget6.getVerticalDimensionBehaviour() == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
                                    i52++;
                                }
                                int i57 = i52;
                                boolean z5 = (i53 == i19 || (this.g0 + i53) + i55 > i19) && bVar5.b != null;
                                if (!z5 && i54 > 0 && (i14 = this.k0) > 0 && i51 > i14) {
                                    z5 = true;
                                }
                                if (z5) {
                                    i42 = i56;
                                    bVar5 = new b(this, i42, this.mLeft, this.mTop, this.mRight, this.mBottom, i19);
                                    bVar5.n = i54;
                                    arrayList.add(bVar5);
                                    i53 = i55;
                                    i51 = 1;
                                } else {
                                    i42 = i56;
                                    i53 = i54 > 0 ? this.g0 + i55 + i53 : i55;
                                }
                                bVar5.a(constraintWidget6);
                                i54++;
                                i52 = i57;
                            }
                            i13 = i52;
                        }
                        int size2 = arrayList.size();
                        ConstraintAnchor constraintAnchor15 = this.mLeft;
                        ConstraintAnchor constraintAnchor16 = this.mTop;
                        ConstraintAnchor constraintAnchor17 = this.mRight;
                        ConstraintAnchor constraintAnchor18 = this.mBottom;
                        int paddingLeft3 = getPaddingLeft();
                        int paddingTop3 = getPaddingTop();
                        int paddingRight4 = getPaddingRight();
                        int paddingBottom4 = getPaddingBottom();
                        int i58 = i42;
                        ConstraintWidget.DimensionBehaviour horizontalDimensionBehaviour2 = getHorizontalDimensionBehaviour();
                        ConstraintAnchor constraintAnchor19 = constraintAnchor15;
                        ConstraintWidget.DimensionBehaviour dimensionBehaviour2 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
                        boolean z6 = horizontalDimensionBehaviour2 == dimensionBehaviour2 || getVerticalDimensionBehaviour() == dimensionBehaviour2;
                        if (i13 > 0 && z6) {
                            for (int i59 = 0; i59 < size2; i59++) {
                                b bVar6 = (b) arrayList.get(i59);
                                if (i58 == 0) {
                                    bVar6.e(i19 - bVar6.d());
                                } else {
                                    bVar6.e(i19 - bVar6.c());
                                }
                            }
                        }
                        ConstraintAnchor constraintAnchor20 = constraintAnchor16;
                        ConstraintAnchor constraintAnchor21 = constraintAnchor17;
                        ConstraintAnchor constraintAnchor22 = constraintAnchor18;
                        int i60 = paddingLeft3;
                        int i61 = paddingTop3;
                        int paddingRight5 = paddingRight4;
                        int paddingBottom5 = paddingBottom4;
                        int iMax3 = 0;
                        int i62 = 0;
                        for (int i63 = 0; i63 < size2; i63++) {
                            b bVar7 = (b) arrayList.get(i63);
                            if (i58 == 0) {
                                if (i63 < size2 - 1) {
                                    constraintAnchor4 = ((b) arrayList.get(i63 + 1)).b.mTop;
                                    paddingBottom5 = 0;
                                } else {
                                    constraintAnchor4 = this.mBottom;
                                    paddingBottom5 = getPaddingBottom();
                                }
                                constraintAnchor22 = constraintAnchor4;
                                ConstraintAnchor constraintAnchor23 = bVar7.b.mBottom;
                                bVar7.f(i58, constraintAnchor19, constraintAnchor20, constraintAnchor21, constraintAnchor22, i60, i61, paddingRight5, paddingBottom5, i19);
                                iMax3 = Math.max(iMax3, bVar7.d());
                                int iC2 = bVar7.c() + i62;
                                if (i63 > 0) {
                                    iC2 += this.g0;
                                }
                                i62 = iC2;
                                constraintAnchor20 = constraintAnchor23;
                                i61 = 0;
                            } else {
                                if (i63 < size2 - 1) {
                                    constraintAnchor3 = ((b) arrayList.get(i63 + 1)).b.mLeft;
                                    paddingRight5 = 0;
                                } else {
                                    constraintAnchor3 = this.mRight;
                                    paddingRight5 = getPaddingRight();
                                }
                                constraintAnchor21 = constraintAnchor3;
                                ConstraintAnchor constraintAnchor24 = bVar7.b.mRight;
                                bVar7.f(i58, constraintAnchor19, constraintAnchor20, constraintAnchor21, constraintAnchor22, i60, i61, paddingRight5, paddingBottom5, i19);
                                int iD2 = bVar7.d() + iMax3;
                                int iMax4 = Math.max(i62, bVar7.c());
                                if (i63 > 0) {
                                    iD2 += this.f0;
                                }
                                i62 = iMax4;
                                iMax3 = iD2;
                                constraintAnchor19 = constraintAnchor24;
                                i60 = 0;
                            }
                        }
                        iArr[0] = iMax3;
                        iArr[1] = i62;
                    }
                }
                i7 = paddingLeft;
                i8 = paddingRight;
                i9 = paddingTop;
            } else {
                iArr = iArr2;
                i7 = paddingLeft;
                i8 = paddingRight;
                i9 = paddingTop;
                int i64 = i6;
                int i65 = this.l0;
                int iCeil2 = this.k0;
                if (i65 == 0) {
                    if (iCeil2 <= 0) {
                        int i66 = 0;
                        iCeil = 0;
                        for (int i67 = 0; i67 < i64; i67++) {
                            if (i67 > 0) {
                                i66 += this.f0;
                            }
                            ConstraintWidget constraintWidget7 = constraintWidgetArr2[i67];
                            if (constraintWidget7 != null) {
                                int iJ3 = j(constraintWidget7, i19) + i66;
                                if (iJ3 > i19) {
                                    break;
                                }
                                iCeil++;
                                i66 = iJ3;
                            }
                        }
                    } else {
                        iCeil = iCeil2;
                    }
                    iCeil2 = 0;
                } else {
                    if (iCeil2 <= 0) {
                        int i68 = 0;
                        int i69 = 0;
                        for (int i70 = 0; i70 < i64; i70++) {
                            if (i70 > 0) {
                                i68 += this.g0;
                            }
                            ConstraintWidget constraintWidget8 = constraintWidgetArr2[i70];
                            if (constraintWidget8 != null) {
                                int i71 = i(constraintWidget8, i19) + i68;
                                if (i71 > i19) {
                                    break;
                                }
                                i69++;
                                i68 = i71;
                            }
                        }
                        iCeil2 = i69;
                    }
                    iCeil = 0;
                }
                if (this.p0 == null) {
                    this.p0 = new int[2];
                }
                boolean z7 = (iCeil2 == 0 && i65 == 1) || (iCeil == 0 && i65 == 0);
                while (!z7) {
                    if (i65 == 0) {
                        iCeil2 = (int) Math.ceil(i64 / iCeil);
                    } else {
                        iCeil = (int) Math.ceil(i64 / iCeil2);
                    }
                    ConstraintWidget[] constraintWidgetArr3 = this.o0;
                    if (constraintWidgetArr3 == null || constraintWidgetArr3.length < iCeil) {
                        this.o0 = new ConstraintWidget[iCeil];
                    } else {
                        Arrays.fill(constraintWidgetArr3, obj);
                    }
                    ConstraintWidget[] constraintWidgetArr4 = this.n0;
                    if (constraintWidgetArr4 == null || constraintWidgetArr4.length < iCeil2) {
                        this.n0 = new ConstraintWidget[iCeil2];
                    } else {
                        Arrays.fill(constraintWidgetArr4, obj);
                    }
                    for (int i72 = 0; i72 < iCeil; i72++) {
                        for (int i73 = 0; i73 < iCeil2; i73++) {
                            int i74 = (i73 * iCeil) + i72;
                            if (i65 == 1) {
                                i74 = (i72 * iCeil2) + i73;
                            }
                            if (i74 < constraintWidgetArr2.length && (constraintWidget = constraintWidgetArr2[i74]) != null) {
                                int iJ4 = j(constraintWidget, i19);
                                ConstraintWidget constraintWidget9 = this.o0[i72];
                                if (constraintWidget9 == null || constraintWidget9.getWidth() < iJ4) {
                                    this.o0[i72] = constraintWidget;
                                }
                                int i75 = i(constraintWidget, i19);
                                ConstraintWidget constraintWidget10 = this.n0[i73];
                                if (constraintWidget10 == null || constraintWidget10.getHeight() < i75) {
                                    this.n0[i73] = constraintWidget;
                                }
                            }
                        }
                    }
                    int iJ5 = 0;
                    for (int i76 = 0; i76 < iCeil; i76++) {
                        ConstraintWidget constraintWidget11 = this.o0[i76];
                        if (constraintWidget11 != null) {
                            if (i76 > 0) {
                                iJ5 += this.f0;
                            }
                            iJ5 = j(constraintWidget11, i19) + iJ5;
                        }
                    }
                    int i77 = 0;
                    for (int i78 = 0; i78 < iCeil2; i78++) {
                        ConstraintWidget constraintWidget12 = this.n0[i78];
                        if (constraintWidget12 != null) {
                            if (i78 > 0) {
                                i77 += this.g0;
                            }
                            i77 = i(constraintWidget12, i19) + i77;
                        }
                    }
                    iArr[0] = iJ5;
                    iArr[1] = i77;
                    if (i65 == 0) {
                        if (iJ5 <= i19 || iCeil <= 1) {
                            z7 = true;
                        } else {
                            iCeil--;
                        }
                    } else if (i77 <= i19 || iCeil2 <= 1) {
                        z7 = true;
                    } else {
                        iCeil2--;
                    }
                    obj = null;
                }
                int[] iArr3 = this.p0;
                iArr3[0] = iCeil;
                iArr3[1] = iCeil2;
                c = 1;
            }
            c = 1;
        } else {
            iArr = iArr2;
            i7 = paddingLeft;
            i8 = paddingRight;
            i9 = paddingTop;
            int i79 = i6;
            int i80 = this.l0;
            if (i79 == 0) {
                c = 1;
            } else {
                if (arrayList.size() == 0) {
                    bVar = new b(this, i80, this.mLeft, this.mTop, this.mRight, this.mBottom, i19);
                    arrayList.add(bVar);
                } else {
                    b bVar8 = (b) arrayList.get(0);
                    bVar8.c = 0;
                    bVar8.b = null;
                    bVar8.l = 0;
                    bVar8.m = 0;
                    bVar8.n = 0;
                    bVar8.o = 0;
                    bVar8.p = 0;
                    bVar8.f(i80, this.mLeft, this.mTop, this.mRight, this.mBottom, getPaddingLeft(), getPaddingTop(), getPaddingRight(), getPaddingBottom(), i19);
                    bVar = bVar8;
                }
                for (int i81 = 0; i81 < i79; i81++) {
                    bVar.a(constraintWidgetArr2[i81]);
                }
                i23 = 0;
                iArr[0] = bVar.d();
                c = 1;
                iArr[1] = bVar.c();
            }
        }
        int iMin = iArr[i23] + i7 + i8;
        int iMin2 = iArr[c] + i9 + paddingBottom;
        if (i == 1073741824) {
            iMin = i2;
        } else if (i == Integer.MIN_VALUE) {
            iMin = Math.min(iMin, i2);
        } else if (i != 0) {
            iMin = i23;
        }
        if (i3 == 1073741824) {
            iMin2 = i4;
        } else if (i3 == Integer.MIN_VALUE) {
            iMin2 = Math.min(iMin2, i4);
        } else if (i3 != 0) {
            iMin2 = i23;
        }
        setMeasure(iMin, iMin2);
        setWidth(iMin);
        setHeight(iMin2);
        needsCallbackFromSolver(this.mWidgetsCount > 0 ? c : i23);
    }

    public void setFirstHorizontalBias(float f) {
        this.b0 = f;
    }

    public void setFirstHorizontalStyle(int i) {
        this.V = i;
    }

    public void setFirstVerticalBias(float f) {
        this.c0 = f;
    }

    public void setFirstVerticalStyle(int i) {
        this.W = i;
    }

    public void setHorizontalAlign(int i) {
        this.h0 = i;
    }

    public void setHorizontalBias(float f) {
        this.Z = f;
    }

    public void setHorizontalGap(int i) {
        this.f0 = i;
    }

    public void setHorizontalStyle(int i) {
        this.T = i;
    }

    public void setLastHorizontalBias(float f) {
        this.d0 = f;
    }

    public void setLastHorizontalStyle(int i) {
        this.X = i;
    }

    public void setLastVerticalBias(float f) {
        this.e0 = f;
    }

    public void setLastVerticalStyle(int i) {
        this.Y = i;
    }

    public void setMaxElementsWrap(int i) {
        this.k0 = i;
    }

    public void setOrientation(int i) {
        this.l0 = i;
    }

    public void setVerticalAlign(int i) {
        this.i0 = i;
    }

    public void setVerticalBias(float f) {
        this.a0 = f;
    }

    public void setVerticalGap(int i) {
        this.g0 = i;
    }

    public void setVerticalStyle(int i) {
        this.U = i;
    }

    public void setWrapMode(int i) {
        this.j0 = i;
    }
}
