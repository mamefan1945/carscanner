package androidx.constraintlayout.core.motion.utils;

import defpackage.va;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ArcCurveFit extends CurveFit {
    public static final int ARC_ABOVE = 5;
    public static final int ARC_BELOW = 4;
    public static final int ARC_START_FLIP = 3;
    public static final int ARC_START_HORIZONTAL = 2;
    public static final int ARC_START_LINEAR = 0;
    public static final int ARC_START_VERTICAL = 1;
    public final double[] a;
    public final va[] b;
    public final boolean c;

    /* JADX WARN: Code duplicated, block: B:20:0x0039  */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r0v0, types: [androidx.constraintlayout.core.motion.utils.ArcCurveFit, androidx.constraintlayout.core.motion.utils.CurveFit] */
    /* JADX WARN: Type inference failed for: r0v1, types: [androidx.constraintlayout.core.motion.utils.ArcCurveFit] */
    /* JADX WARN: Type inference failed for: r0v17 */
    /* JADX WARN: Type inference failed for: r0v18 */
    /* JADX WARN: Type inference failed for: r21v0, types: [boolean] */
    /* JADX WARN: Type inference failed for: r23v0 */
    /* JADX WARN: Type inference failed for: r5v10 */
    /* JADX WARN: Type inference failed for: r5v11 */
    /* JADX WARN: Type inference failed for: r5v12 */
    /* JADX WARN: Type inference failed for: r5v2 */
    /* JADX WARN: Type inference failed for: r5v5 */
    /* JADX WARN: Type inference failed for: r5v6 */
    /* JADX WARN: Type inference failed for: r5v7 */
    /* JADX WARN: Type inference failed for: r5v8 */
    /* JADX WARN: Type inference failed for: r5v9 */
    /* JADX WARN: Type inference failed for: r6v0 */
    /* JADX WARN: Type inference failed for: r6v1 */
    /* JADX WARN: Type inference failed for: r6v2 */
    /* JADX WARN: Type inference failed for: r6v3 */
    /* JADX WARN: Type inference failed for: r6v4 */
    /* JADX WARN: Type inference failed for: r6v5 */
    /* JADX WARN: Type inference failed for: r6v6 */
    /* JADX WARN: Type inference failed for: r6v7 */
    /* JADX WARN: Type inference failed for: r6v8 */
    public ArcCurveFit(int[] iArr, double[] dArr, double[][] dArr2) {
        ?? r6;
        ?? r5;
        double d;
        boolean z;
        double[] dArr3;
        boolean z2;
        ?? r7;
        double[] dArr4 = dArr;
        ?? curveFit = new CurveFit();
        boolean z3 = true;
        curveFit.c = true;
        curveFit.a = dArr4;
        curveFit.b = new va[dArr4.length - 1];
        char c = 0;
        boolean z4 = true;
        ?? r8 = 1;
        int i = 0;
        ?? r0 = curveFit;
        while (true) {
            va[] vaVarArr = r0.b;
            if (i >= vaVarArr.length) {
                return;
            }
            int i2 = iArr[i];
            if (i2 == 0) {
                r6 = 3;
                r5 = z4;
            } else if (i2 != z3) {
                r5 = z4;
                r6 = r8;
                if (i2 != 2) {
                    if (i2 == 3) {
                        if (z4 != z3) {
                            r7 = z3;
                        }
                        r6 = r7;
                        r5 = r7;
                    } else if (i2 == 4) {
                        r6 = 4;
                        r5 = z4;
                    } else if (i2 == 5) {
                        r6 = 5;
                        r5 = z4;
                    }
                }
                r7 = 2;
                r6 = r7;
                r5 = r7;
            } else {
                r7 = z3;
                r6 = r7;
                r5 = r7;
            }
            double d2 = dArr4[i];
            int i3 = i + 1;
            double d3 = dArr4[i3];
            double[] dArr5 = dArr2[i];
            double d4 = dArr5[c];
            boolean z5 = z3;
            ?? r21 = c;
            double d5 = dArr5[z5 ? 1 : 0];
            double[] dArr6 = dArr2[i3];
            double d6 = dArr6[r21 == true ? 1 : 0];
            int i4 = i;
            ?? r23 = r5;
            double d7 = dArr6[z5 ? 1 : 0];
            va vaVar = new va();
            vaVar.r = r21;
            double d8 = d6 - d4;
            double d9 = d7 - d5;
            boolean z6 = z5 ? 1 : 0;
            if (r6 != z6) {
                if (r6 == 4) {
                    z2 = d9 > 0.0d;
                    vaVar.q = z2;
                } else if (r6 != 5) {
                    z2 = false;
                    vaVar.q = false;
                } else {
                    z2 = d9 < 0.0d;
                    vaVar.q = z2;
                }
                d = d2;
                z = z2;
                z6 = true;
            } else {
                vaVar.q = z6;
                d = d2;
                z = z6 ? 1 : 0;
            }
            vaVar.c = d;
            vaVar.d = d3;
            double d10 = d3 - d;
            double d11 = 1.0d / d10;
            vaVar.i = d11;
            if (3 == r6) {
                vaVar.r = z6;
            } else {
                if (Math.abs(d8) < 0.001d || Math.abs(d9) < 0.001d) {
                    z6 = true;
                } else {
                    double[] dArr7 = new double[101];
                    vaVar.a = dArr7;
                    vaVar.j = ((double) (z ? -1 : 1)) * d8;
                    vaVar.k = ((double) (z ? 1 : -1)) * d9;
                    vaVar.l = z ? d6 : d4;
                    vaVar.m = z ? d5 : d7;
                    double d12 = d5 - d7;
                    double dHypot = 0.0d;
                    double d13 = 0.0d;
                    double d14 = 0.0d;
                    int i5 = 0;
                    while (true) {
                        dArr3 = va.s;
                        if (i5 >= 91) {
                            break;
                        }
                        double d15 = d14;
                        double radians = Math.toRadians((((double) i5) * 90.0d) / 90.0d);
                        double dSin = Math.sin(radians) * d8;
                        double dCos = Math.cos(radians) * d12;
                        if (i5 > 0) {
                            dHypot += Math.hypot(dSin - d13, dCos - d15);
                            dArr3[i5] = dHypot;
                        }
                        i5++;
                        d14 = dCos;
                        d13 = dSin;
                        vaVar = vaVar;
                    }
                    vaVar = vaVar;
                    vaVar.b = dHypot;
                    for (int i6 = 0; i6 < 91; i6++) {
                        dArr3[i6] = dArr3[i6] / dHypot;
                    }
                    for (int i7 = 0; i7 < 101; i7++) {
                        double d16 = ((double) i7) / 100.0d;
                        int iBinarySearch = Arrays.binarySearch(dArr3, d16);
                        if (iBinarySearch >= 0) {
                            dArr7[i7] = ((double) iBinarySearch) / 90.0d;
                        } else if (iBinarySearch == -1) {
                            dArr7[i7] = 0.0d;
                        } else {
                            int i8 = -iBinarySearch;
                            int i9 = i8 - 2;
                            double d17 = dArr3[i9];
                            dArr7[i7] = (((d16 - d17) / (dArr3[i8 - 1] - d17)) + ((double) i9)) / 90.0d;
                        }
                    }
                    vaVar.n = vaVar.b * vaVar.i;
                    z6 = true;
                }
                vaVarArr[i4] = vaVar;
                r0 = this;
                dArr4 = dArr;
                z3 = z6;
                i = i3;
                z4 = r23 == true ? 1 : 0;
                c = 0;
                r8 = r6;
            }
            vaVar.r = z6;
            vaVar.e = d4;
            vaVar.f = d6;
            vaVar.g = d5;
            vaVar.h = d7;
            double dHypot2 = Math.hypot(d9, d8);
            vaVar.b = dHypot2;
            vaVar.n = dHypot2 * d11;
            vaVar.l = d8 / d10;
            vaVar.m = d9 / d10;
            vaVarArr[i4] = vaVar;
            r0 = this;
            dArr4 = dArr;
            z3 = z6;
            i = i3;
            z4 = r23 == true ? 1 : 0;
            c = 0;
            r8 = r6;
        }
    }

    @Override // androidx.constraintlayout.core.motion.utils.CurveFit
    public void getPos(double d, double[] dArr) {
        boolean z = this.c;
        va[] vaVarArr = this.b;
        if (z) {
            va vaVar = vaVarArr[0];
            double d2 = vaVar.c;
            if (d < d2) {
                double d3 = d - d2;
                if (vaVar.r) {
                    double dC = vaVar.c(d2);
                    va vaVar2 = vaVarArr[0];
                    dArr[0] = (vaVar2.l * d3) + dC;
                    dArr[1] = (d3 * vaVarArr[0].m) + vaVar2.d(d2);
                    return;
                }
                vaVar.g(d2);
                dArr[0] = (vaVarArr[0].a() * d3) + vaVarArr[0].e();
                dArr[1] = (vaVarArr[0].b() * d3) + vaVarArr[0].f();
                return;
            }
            if (d > vaVarArr[vaVarArr.length - 1].d) {
                double d4 = vaVarArr[vaVarArr.length - 1].d;
                double d5 = d - d4;
                int length = vaVarArr.length - 1;
                va vaVar3 = vaVarArr[length];
                if (vaVar3.r) {
                    double dC2 = vaVar3.c(d4);
                    va vaVar4 = vaVarArr[length];
                    dArr[0] = (vaVar4.l * d5) + dC2;
                    dArr[1] = (d5 * vaVarArr[length].m) + vaVar4.d(d4);
                    return;
                }
                vaVar3.g(d);
                dArr[0] = (vaVarArr[length].a() * d5) + vaVarArr[length].e();
                dArr[1] = (vaVarArr[length].b() * d5) + vaVarArr[length].f();
                return;
            }
        } else {
            double d6 = vaVarArr[0].c;
            if (d < d6) {
                d = d6;
            }
            if (d > vaVarArr[vaVarArr.length - 1].d) {
                d = vaVarArr[vaVarArr.length - 1].d;
            }
        }
        for (int i = 0; i < vaVarArr.length; i++) {
            va vaVar5 = vaVarArr[i];
            if (d <= vaVar5.d) {
                if (vaVar5.r) {
                    dArr[0] = vaVar5.c(d);
                    dArr[1] = vaVarArr[i].d(d);
                    return;
                } else {
                    vaVar5.g(d);
                    dArr[0] = vaVarArr[i].e();
                    dArr[1] = vaVarArr[i].f();
                    return;
                }
            }
        }
    }

    @Override // androidx.constraintlayout.core.motion.utils.CurveFit
    public void getSlope(double d, double[] dArr) {
        va[] vaVarArr = this.b;
        double d2 = vaVarArr[0].c;
        if (d < d2) {
            d = d2;
        } else if (d > vaVarArr[vaVarArr.length - 1].d) {
            d = vaVarArr[vaVarArr.length - 1].d;
        }
        for (int i = 0; i < vaVarArr.length; i++) {
            va vaVar = vaVarArr[i];
            if (d <= vaVar.d) {
                if (vaVar.r) {
                    dArr[0] = vaVar.l;
                    dArr[1] = vaVar.m;
                    return;
                } else {
                    vaVar.g(d);
                    dArr[0] = vaVarArr[i].a();
                    dArr[1] = vaVarArr[i].b();
                    return;
                }
            }
        }
    }

    @Override // androidx.constraintlayout.core.motion.utils.CurveFit
    public double[] getTimePoints() {
        return this.a;
    }

    @Override // androidx.constraintlayout.core.motion.utils.CurveFit
    public double getSlope(double d, int i) {
        va[] vaVarArr = this.b;
        double d2 = vaVarArr[0].c;
        if (d < d2) {
            d = d2;
        }
        if (d > vaVarArr[vaVarArr.length - 1].d) {
            d = vaVarArr[vaVarArr.length - 1].d;
        }
        for (int i2 = 0; i2 < vaVarArr.length; i2++) {
            va vaVar = vaVarArr[i2];
            if (d <= vaVar.d) {
                if (vaVar.r) {
                    if (i == 0) {
                        return vaVar.l;
                    }
                    return vaVar.m;
                }
                vaVar.g(d);
                if (i == 0) {
                    return vaVarArr[i2].a();
                }
                return vaVarArr[i2].b();
            }
        }
        return Double.NaN;
    }

    @Override // androidx.constraintlayout.core.motion.utils.CurveFit
    public void getPos(double d, float[] fArr) {
        boolean z = this.c;
        va[] vaVarArr = this.b;
        if (z) {
            va vaVar = vaVarArr[0];
            double d2 = vaVar.c;
            if (d < d2) {
                double d3 = d - d2;
                if (vaVar.r) {
                    double dC = vaVar.c(d2);
                    va vaVar2 = vaVarArr[0];
                    fArr[0] = (float) ((vaVar2.l * d3) + dC);
                    fArr[1] = (float) ((d3 * vaVarArr[0].m) + vaVar2.d(d2));
                    return;
                }
                vaVar.g(d2);
                fArr[0] = (float) ((vaVarArr[0].a() * d3) + vaVarArr[0].e());
                fArr[1] = (float) ((vaVarArr[0].b() * d3) + vaVarArr[0].f());
                return;
            }
            if (d > vaVarArr[vaVarArr.length - 1].d) {
                double d4 = vaVarArr[vaVarArr.length - 1].d;
                double d5 = d - d4;
                int length = vaVarArr.length - 1;
                va vaVar3 = vaVarArr[length];
                if (vaVar3.r) {
                    double dC2 = vaVar3.c(d4);
                    va vaVar4 = vaVarArr[length];
                    fArr[0] = (float) ((vaVar4.l * d5) + dC2);
                    fArr[1] = (float) ((d5 * vaVarArr[length].m) + vaVar4.d(d4));
                    return;
                }
                vaVar3.g(d);
                fArr[0] = (float) vaVarArr[length].e();
                fArr[1] = (float) vaVarArr[length].f();
                return;
            }
        } else {
            double d6 = vaVarArr[0].c;
            if (d < d6) {
                d = d6;
            } else if (d > vaVarArr[vaVarArr.length - 1].d) {
                d = vaVarArr[vaVarArr.length - 1].d;
            }
        }
        for (int i = 0; i < vaVarArr.length; i++) {
            va vaVar5 = vaVarArr[i];
            if (d <= vaVar5.d) {
                if (vaVar5.r) {
                    fArr[0] = (float) vaVar5.c(d);
                    fArr[1] = (float) vaVarArr[i].d(d);
                    return;
                } else {
                    vaVar5.g(d);
                    fArr[0] = (float) vaVarArr[i].e();
                    fArr[1] = (float) vaVarArr[i].f();
                    return;
                }
            }
        }
    }

    @Override // androidx.constraintlayout.core.motion.utils.CurveFit
    public double getPos(double d, int i) {
        double dF;
        double dB;
        boolean z = this.c;
        va[] vaVarArr = this.b;
        if (z) {
            va vaVar = vaVarArr[0];
            double d2 = vaVar.c;
            if (d < d2) {
                double d3 = d - d2;
                if (vaVar.r) {
                    if (i == 0) {
                        return (d3 * vaVarArr[0].l) + vaVar.c(d2);
                    }
                    return (d3 * vaVarArr[0].m) + vaVar.d(d2);
                }
                vaVar.g(d2);
                if (i == 0) {
                    dF = vaVarArr[0].e();
                    dB = vaVarArr[0].a();
                } else {
                    dF = vaVarArr[0].f();
                    dB = vaVarArr[0].b();
                }
                return (dB * d3) + dF;
            }
            if (d > vaVarArr[vaVarArr.length - 1].d) {
                double d4 = vaVarArr[vaVarArr.length - 1].d;
                double d5 = d - d4;
                int length = vaVarArr.length - 1;
                if (i == 0) {
                    return (d5 * vaVarArr[length].l) + vaVarArr[length].c(d4);
                }
                return (d5 * vaVarArr[length].m) + vaVarArr[length].d(d4);
            }
        } else {
            double d6 = vaVarArr[0].c;
            if (d < d6) {
                d = d6;
            } else if (d > vaVarArr[vaVarArr.length - 1].d) {
                d = vaVarArr[vaVarArr.length - 1].d;
            }
        }
        for (int i2 = 0; i2 < vaVarArr.length; i2++) {
            va vaVar2 = vaVarArr[i2];
            if (d <= vaVar2.d) {
                if (vaVar2.r) {
                    if (i == 0) {
                        return vaVar2.c(d);
                    }
                    return vaVar2.d(d);
                }
                vaVar2.g(d);
                if (i == 0) {
                    return vaVarArr[i2].e();
                }
                return vaVarArr[i2].f();
            }
        }
        return Double.NaN;
    }
}
