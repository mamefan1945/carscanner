package androidx.constraintlayout.core.widgets;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b {
    public int a;
    public ConstraintAnchor d;
    public ConstraintAnchor e;
    public ConstraintAnchor f;
    public ConstraintAnchor g;
    public int h;
    public int i;
    public int j;
    public int k;
    public int q;
    public final /* synthetic */ Flow r;
    public ConstraintWidget b = null;
    public int c = 0;
    public int l = 0;
    public int m = 0;
    public int n = 0;
    public int o = 0;
    public int p = 0;

    public b(Flow flow, int i, ConstraintAnchor constraintAnchor, ConstraintAnchor constraintAnchor2, ConstraintAnchor constraintAnchor3, ConstraintAnchor constraintAnchor4, int i2) {
        this.r = flow;
        this.h = 0;
        this.i = 0;
        this.j = 0;
        this.k = 0;
        this.q = 0;
        this.a = i;
        this.d = constraintAnchor;
        this.e = constraintAnchor2;
        this.f = constraintAnchor3;
        this.g = constraintAnchor4;
        this.h = flow.getPaddingLeft();
        this.i = flow.getPaddingTop();
        this.j = flow.getPaddingRight();
        this.k = flow.getPaddingBottom();
        this.q = i2;
    }

    public final void a(ConstraintWidget constraintWidget) {
        int i = this.a;
        int i2 = this.q;
        Flow flow = this.r;
        if (i == 0) {
            int iJ = flow.j(constraintWidget, i2);
            if (constraintWidget.getHorizontalDimensionBehaviour() == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
                this.p++;
                iJ = 0;
            }
            this.l = iJ + (constraintWidget.getVisibility() != 8 ? flow.f0 : 0) + this.l;
            int i3 = flow.i(constraintWidget, this.q);
            if (this.b == null || this.c < i3) {
                this.b = constraintWidget;
                this.c = i3;
                this.m = i3;
            }
        } else {
            int iJ2 = flow.j(constraintWidget, i2);
            int i4 = flow.i(constraintWidget, this.q);
            if (constraintWidget.getVerticalDimensionBehaviour() == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT) {
                this.p++;
                i4 = 0;
            }
            this.m = i4 + (constraintWidget.getVisibility() != 8 ? flow.g0 : 0) + this.m;
            if (this.b == null || this.c < iJ2) {
                this.b = constraintWidget;
                this.c = iJ2;
                this.l = iJ2;
            }
        }
        this.o++;
    }

    /* JADX WARN: Code duplicated, block: B:86:0x00f5 A[PHI: r2 r15
  0x00f5: PHI (r2v41 float) = (r2v37 float), (r2v42 float) binds: [B:93:0x0103, B:85:0x00f3] A[DONT_GENERATE, DONT_INLINE]
  0x00f5: PHI (r15v6 int) = (r15v3 int), (r15v7 int) binds: [B:93:0x0103, B:85:0x00f3] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:87:0x00f8 A[PHI: r2 r15
  0x00f8: PHI (r2v38 float) = (r2v37 float), (r2v42 float) binds: [B:93:0x0103, B:85:0x00f3] A[DONT_GENERATE, DONT_INLINE]
  0x00f8: PHI (r15v4 int) = (r15v3 int), (r15v7 int) binds: [B:93:0x0103, B:85:0x00f3] A[DONT_GENERATE, DONT_INLINE]] */
    public final void b(int i, boolean z, boolean z2) {
        Flow flow;
        int i2;
        ConstraintWidget constraintWidget;
        char c;
        int i3;
        float f;
        int i4;
        int i5 = this.o;
        int i6 = 0;
        while (true) {
            flow = this.r;
            if (i6 >= i5 || (i4 = this.n + i6) >= flow.r0) {
                break;
            }
            ConstraintWidget constraintWidget2 = flow.q0[i4];
            if (constraintWidget2 != null) {
                constraintWidget2.resetAnchors();
            }
            i6++;
        }
        if (i5 == 0 || this.b == null) {
            return;
        }
        boolean z3 = z2 && i == 0;
        int i7 = -1;
        int i8 = -1;
        for (int i9 = 0; i9 < i5; i9++) {
            int i10 = this.n + (z ? (i5 - 1) - i9 : i9);
            if (i10 >= flow.r0) {
                break;
            }
            ConstraintWidget constraintWidget3 = flow.q0[i10];
            if (constraintWidget3 != null && constraintWidget3.getVisibility() == 0) {
                if (i7 == -1) {
                    i7 = i9;
                }
                i8 = i9;
            }
        }
        int i11 = this.a;
        ConstraintWidget constraintWidget4 = this.b;
        ConstraintWidget constraintWidget5 = null;
        if (i11 != 0) {
            constraintWidget4.setHorizontalChainStyle(flow.T);
            int i12 = this.h;
            if (i > 0) {
                i12 += flow.f0;
            }
            if (z) {
                constraintWidget4.mRight.connect(this.f, i12);
                if (z2) {
                    constraintWidget4.mLeft.connect(this.d, this.j);
                }
                if (i > 0) {
                    this.f.mOwner.mLeft.connect(constraintWidget4.mRight, 0);
                }
            } else {
                constraintWidget4.mLeft.connect(this.d, i12);
                if (z2) {
                    constraintWidget4.mRight.connect(this.f, this.j);
                }
                if (i > 0) {
                    this.d.mOwner.mRight.connect(constraintWidget4.mLeft, 0);
                }
            }
            int i13 = 0;
            while (i13 < i5) {
                int i14 = this.n + i13;
                if (i14 >= flow.r0) {
                    return;
                }
                ConstraintWidget constraintWidget6 = flow.q0[i14];
                if (constraintWidget6 == null) {
                    constraintWidget6 = constraintWidget5;
                } else {
                    if (i13 == 0) {
                        constraintWidget6.connect(constraintWidget6.mTop, this.e, this.i);
                        int i15 = flow.U;
                        float f2 = flow.a0;
                        if (this.n != 0 || (i2 = flow.W) == -1) {
                            if (z2 && (i2 = flow.Y) != -1) {
                                f2 = flow.e0;
                            }
                            constraintWidget6.setVerticalChainStyle(i15);
                            constraintWidget6.setVerticalBiasPercent(f2);
                        } else {
                            f2 = flow.c0;
                        }
                        i15 = i2;
                        constraintWidget6.setVerticalChainStyle(i15);
                        constraintWidget6.setVerticalBiasPercent(f2);
                    }
                    if (i13 == i5 - 1) {
                        constraintWidget6.connect(constraintWidget6.mBottom, this.g, this.k);
                    }
                    if (constraintWidget5 != null) {
                        constraintWidget6.mTop.connect(constraintWidget5.mBottom, flow.g0);
                        if (i13 == i7) {
                            constraintWidget6.mTop.setGoneMargin(this.i);
                        }
                        constraintWidget5.mBottom.connect(constraintWidget6.mTop, 0);
                        if (i13 == i8 + 1) {
                            constraintWidget5.mBottom.setGoneMargin(this.k);
                        }
                    }
                    if (constraintWidget6 != constraintWidget4) {
                        int i16 = flow.h0;
                        if (z) {
                            if (i16 == 0) {
                                constraintWidget6.mRight.connect(constraintWidget4.mRight, 0);
                            } else if (i16 == 1) {
                                constraintWidget6.mLeft.connect(constraintWidget4.mLeft, 0);
                            } else if (i16 == 2) {
                                constraintWidget6.mLeft.connect(constraintWidget4.mLeft, 0);
                                constraintWidget6.mRight.connect(constraintWidget4.mRight, 0);
                            }
                        } else if (i16 == 0) {
                            constraintWidget6.mLeft.connect(constraintWidget4.mLeft, 0);
                        } else if (i16 == 1) {
                            constraintWidget6.mRight.connect(constraintWidget4.mRight, 0);
                        } else if (i16 == 2) {
                            ConstraintAnchor constraintAnchor = constraintWidget6.mLeft;
                            if (z3) {
                                constraintAnchor.connect(this.d, this.h);
                                constraintWidget6.mRight.connect(this.f, this.j);
                            } else {
                                constraintAnchor.connect(constraintWidget4.mLeft, 0);
                                constraintWidget6.mRight.connect(constraintWidget4.mRight, 0);
                            }
                        }
                    }
                    i13++;
                    constraintWidget5 = constraintWidget6;
                }
                i13++;
                constraintWidget5 = constraintWidget6;
            }
            return;
        }
        constraintWidget4.setVerticalChainStyle(flow.U);
        int i17 = this.i;
        if (i > 0) {
            i17 += flow.g0;
        }
        constraintWidget4.mTop.connect(this.e, i17);
        if (z2) {
            constraintWidget4.mBottom.connect(this.g, this.k);
        }
        if (i > 0) {
            this.e.mOwner.mBottom.connect(constraintWidget4.mTop, 0);
        }
        char c2 = 3;
        if (flow.i0 != 3 || constraintWidget4.hasBaseline()) {
            constraintWidget = constraintWidget4;
            break;
        }
        int i18 = 0;
        while (true) {
            if (i18 < i5) {
                int i19 = this.n + (z ? (i5 - 1) - i18 : i18);
                if (i19 < flow.r0) {
                    constraintWidget = flow.q0[i19];
                    if (constraintWidget.hasBaseline()) {
                        break;
                    } else {
                        i18++;
                    }
                }
            }
            constraintWidget = constraintWidget4;
            break;
        }
        int i20 = 0;
        while (i20 < i5) {
            int i21 = z ? (i5 - 1) - i20 : i20;
            int i22 = this.n + i21;
            if (i22 >= flow.r0) {
                return;
            }
            ConstraintWidget constraintWidget7 = flow.q0[i22];
            if (constraintWidget7 == null) {
                constraintWidget7 = constraintWidget5;
                c = c2;
            } else {
                if (i20 == 0) {
                    constraintWidget7.connect(constraintWidget7.mLeft, this.d, this.h);
                }
                if (i21 == 0) {
                    int i23 = flow.T;
                    float f3 = flow.Z;
                    if (z) {
                        f3 = 1.0f - f3;
                    }
                    if (this.n == 0 && (i3 = flow.V) != -1) {
                        f = flow.b0;
                        if (z) {
                            f3 = 1.0f - f;
                        } else {
                            f3 = f;
                        }
                        i23 = i3;
                    } else if (z2 && (i3 = flow.X) != -1) {
                        f = flow.d0;
                        if (z) {
                            f3 = 1.0f - f;
                        } else {
                            f3 = f;
                        }
                        i23 = i3;
                    }
                    constraintWidget7.setHorizontalChainStyle(i23);
                    constraintWidget7.setHorizontalBiasPercent(f3);
                }
                if (i20 == i5 - 1) {
                    constraintWidget7.connect(constraintWidget7.mRight, this.f, this.j);
                }
                if (constraintWidget5 != null) {
                    constraintWidget7.mLeft.connect(constraintWidget5.mRight, flow.f0);
                    if (i20 == i7) {
                        constraintWidget7.mLeft.setGoneMargin(this.h);
                    }
                    constraintWidget5.mRight.connect(constraintWidget7.mLeft, 0);
                    if (i20 == i8 + 1) {
                        constraintWidget5.mRight.setGoneMargin(this.j);
                    }
                }
                if (constraintWidget7 != constraintWidget4) {
                    c = 3;
                    if (flow.i0 == 3 && constraintWidget.hasBaseline() && constraintWidget7 != constraintWidget && constraintWidget7.hasBaseline()) {
                        constraintWidget7.mBaseline.connect(constraintWidget.mBaseline, 0);
                    } else {
                        int i24 = flow.i0;
                        if (i24 == 0) {
                            constraintWidget7.mTop.connect(constraintWidget4.mTop, 0);
                        } else if (i24 != 1) {
                            ConstraintAnchor constraintAnchor2 = constraintWidget7.mTop;
                            if (z3) {
                                constraintAnchor2.connect(this.e, this.i);
                                constraintWidget7.mBottom.connect(this.g, this.k);
                            } else {
                                constraintAnchor2.connect(constraintWidget4.mTop, 0);
                                constraintWidget7.mBottom.connect(constraintWidget4.mBottom, 0);
                            }
                        } else {
                            constraintWidget7.mBottom.connect(constraintWidget4.mBottom, 0);
                        }
                    }
                } else {
                    c = 3;
                }
            }
            i20++;
            c2 = c;
            constraintWidget5 = constraintWidget7;
        }
    }

    public final int c() {
        int i = this.a;
        int i2 = this.m;
        return i == 1 ? i2 - this.r.g0 : i2;
    }

    public final int d() {
        int i = this.a;
        int i2 = this.l;
        return i == 0 ? i2 - this.r.f0 : i2;
    }

    public final void e(int i) {
        Flow flow;
        int i2;
        int i3 = this.p;
        if (i3 == 0) {
            return;
        }
        int i4 = this.o;
        int i5 = i / i3;
        int i6 = 0;
        while (true) {
            flow = this.r;
            if (i6 >= i4 || (i2 = this.n + i6) >= flow.r0) {
                break;
            }
            ConstraintWidget constraintWidget = flow.q0[i2];
            if (this.a == 0) {
                if (constraintWidget != null && constraintWidget.getHorizontalDimensionBehaviour() == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT && constraintWidget.mMatchConstraintDefaultWidth == 0) {
                    flow.measure(constraintWidget, ConstraintWidget.DimensionBehaviour.FIXED, i5, constraintWidget.getVerticalDimensionBehaviour(), constraintWidget.getHeight());
                }
            } else if (constraintWidget != null && constraintWidget.getVerticalDimensionBehaviour() == ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT && constraintWidget.mMatchConstraintDefaultHeight == 0) {
                int i7 = i5;
                flow.measure(constraintWidget, constraintWidget.getHorizontalDimensionBehaviour(), constraintWidget.getWidth(), ConstraintWidget.DimensionBehaviour.FIXED, i7);
                i5 = i7;
            }
            i6++;
        }
        this.l = 0;
        this.m = 0;
        this.b = null;
        this.c = 0;
        int i8 = this.o;
        for (int i9 = 0; i9 < i8; i9++) {
            int i10 = this.n + i9;
            if (i10 >= flow.r0) {
                return;
            }
            ConstraintWidget constraintWidget2 = flow.q0[i10];
            if (this.a == 0) {
                int width = constraintWidget2.getWidth();
                int i11 = flow.f0;
                if (constraintWidget2.getVisibility() == 8) {
                    i11 = 0;
                }
                this.l = width + i11 + this.l;
                int i12 = flow.i(constraintWidget2, this.q);
                if (this.b == null || this.c < i12) {
                    this.b = constraintWidget2;
                    this.c = i12;
                    this.m = i12;
                }
            } else {
                int iJ = flow.j(constraintWidget2, this.q);
                int i13 = flow.i(constraintWidget2, this.q);
                int i14 = flow.g0;
                if (constraintWidget2.getVisibility() == 8) {
                    i14 = 0;
                }
                this.m = i13 + i14 + this.m;
                if (this.b == null || this.c < iJ) {
                    this.b = constraintWidget2;
                    this.c = iJ;
                    this.l = iJ;
                }
            }
        }
    }

    public final void f(int i, ConstraintAnchor constraintAnchor, ConstraintAnchor constraintAnchor2, ConstraintAnchor constraintAnchor3, ConstraintAnchor constraintAnchor4, int i2, int i3, int i4, int i5, int i6) {
        this.a = i;
        this.d = constraintAnchor;
        this.e = constraintAnchor2;
        this.f = constraintAnchor3;
        this.g = constraintAnchor4;
        this.h = i2;
        this.i = i3;
        this.j = i4;
        this.k = i5;
        this.q = i6;
    }
}
