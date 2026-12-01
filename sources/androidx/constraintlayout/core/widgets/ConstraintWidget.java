package androidx.constraintlayout.core.widgets;

import androidx.constraintlayout.core.Cache;
import androidx.constraintlayout.core.LinearSystem;
import androidx.constraintlayout.core.Metrics;
import androidx.constraintlayout.core.SolverVariable;
import androidx.constraintlayout.core.state.WidgetFrame;
import androidx.constraintlayout.core.widgets.analyzer.ChainRun;
import androidx.constraintlayout.core.widgets.analyzer.DependencyNode;
import androidx.constraintlayout.core.widgets.analyzer.HorizontalWidgetRun;
import androidx.constraintlayout.core.widgets.analyzer.VerticalWidgetRun;
import androidx.constraintlayout.core.widgets.analyzer.WidgetRun;
import androidx.exifinterface.media.ExifInterface;
import defpackage.b2;
import defpackage.gi0;
import defpackage.qf;
import java.lang.ref.WeakReference;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ConstraintWidget {
    public static final int ANCHOR_BASELINE = 4;
    public static final int ANCHOR_BOTTOM = 3;
    public static final int ANCHOR_LEFT = 0;
    public static final int ANCHOR_RIGHT = 1;
    public static final int ANCHOR_TOP = 2;
    public static final int BOTH = 2;
    public static final int CHAIN_PACKED = 2;
    public static final int CHAIN_SPREAD = 0;
    public static final int CHAIN_SPREAD_INSIDE = 1;
    public static float DEFAULT_BIAS = 0.5f;
    protected static final int DIRECT = 2;
    public static final int GONE = 8;
    public static final int HORIZONTAL = 0;
    public static final int INVISIBLE = 4;
    public static final int MATCH_CONSTRAINT_PERCENT = 2;
    public static final int MATCH_CONSTRAINT_RATIO = 3;
    public static final int MATCH_CONSTRAINT_RATIO_RESOLVED = 4;
    public static final int MATCH_CONSTRAINT_SPREAD = 0;
    public static final int MATCH_CONSTRAINT_WRAP = 1;
    protected static final int SOLVER = 1;
    public static final int UNKNOWN = -1;
    public static final int VERTICAL = 1;
    public static final int VISIBLE = 0;
    public static final int WRAP_BEHAVIOR_HORIZONTAL_ONLY = 1;
    public static final int WRAP_BEHAVIOR_INCLUDED = 0;
    public static final int WRAP_BEHAVIOR_SKIPPED = 3;
    public static final int WRAP_BEHAVIOR_VERTICAL_ONLY = 2;
    public int A;
    public int B;
    public boolean C;
    public String D;
    public String E;
    public int F;
    public int G;
    public ConstraintWidget H;
    public ConstraintWidget I;
    public boolean a;
    public final boolean b;
    public int c;
    public int d;
    public boolean e;
    public boolean f;
    public WidgetFrame frame;
    public boolean g;
    public boolean h;
    public ChainRun horizontalChainRun;
    public int horizontalGroup;
    public int i;
    public boolean[] isTerminalWidget;
    public int j;
    public float k;
    public int[] l;
    public boolean m;
    protected ArrayList<ConstraintAnchor> mAnchors;
    public ConstraintAnchor mBaseline;
    public ConstraintAnchor mBottom;
    public ConstraintAnchor mCenter;
    public float mCircleConstraintAngle;
    public float mDimensionRatio;
    protected int mDimensionRatioSide;
    public int mHorizontalResolution;
    public HorizontalWidgetRun mHorizontalRun;
    public boolean mIsHeightWrapContent;
    public boolean mIsWidthWrapContent;
    public ConstraintAnchor mLeft;
    public ConstraintAnchor[] mListAnchors;
    public DimensionBehaviour[] mListDimensionBehaviors;
    protected ConstraintWidget[] mListNextMatchConstraintsWidget;
    public int mMatchConstraintDefaultHeight;
    public int mMatchConstraintDefaultWidth;
    public int mMatchConstraintMaxHeight;
    public int mMatchConstraintMaxWidth;
    public int mMatchConstraintMinHeight;
    public int mMatchConstraintMinWidth;
    public float mMatchConstraintPercentHeight;
    public float mMatchConstraintPercentWidth;
    protected int mMinHeight;
    protected int mMinWidth;
    protected ConstraintWidget[] mNextChainWidget;
    protected int mOffsetX;
    protected int mOffsetY;
    public ConstraintWidget mParent;
    public int[] mResolvedMatchConstraintDefault;
    public ConstraintAnchor mRight;
    public ConstraintAnchor mTop;
    public int mVerticalResolution;
    public VerticalWidgetRun mVerticalRun;
    public float[] mWeight;
    protected int mX;
    protected int mY;
    public boolean measured;
    public boolean n;
    public boolean o;
    public int p;
    public int q;
    public final ConstraintAnchor r;
    public WidgetRun[] run;
    public final ConstraintAnchor s;
    public String stringId;
    public final boolean[] t;
    public int u;
    public int v;
    public ChainRun verticalChainRun;
    public int verticalGroup;
    public int w;
    public float x;
    public float y;
    public Object z;

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class DimensionBehaviour {
        public static final DimensionBehaviour FIXED;
        public static final DimensionBehaviour MATCH_CONSTRAINT;
        public static final DimensionBehaviour MATCH_PARENT;
        public static final DimensionBehaviour WRAP_CONTENT;
        public static final /* synthetic */ DimensionBehaviour[] a;

        static {
            DimensionBehaviour dimensionBehaviour = new DimensionBehaviour("FIXED", 0);
            FIXED = dimensionBehaviour;
            DimensionBehaviour dimensionBehaviour2 = new DimensionBehaviour("WRAP_CONTENT", 1);
            WRAP_CONTENT = dimensionBehaviour2;
            DimensionBehaviour dimensionBehaviour3 = new DimensionBehaviour("MATCH_CONSTRAINT", 2);
            MATCH_CONSTRAINT = dimensionBehaviour3;
            DimensionBehaviour dimensionBehaviour4 = new DimensionBehaviour("MATCH_PARENT", 3);
            MATCH_PARENT = dimensionBehaviour4;
            a = new DimensionBehaviour[]{dimensionBehaviour, dimensionBehaviour2, dimensionBehaviour3, dimensionBehaviour4};
        }

        public static DimensionBehaviour valueOf(String str) {
            return (DimensionBehaviour) Enum.valueOf(DimensionBehaviour.class, str);
        }

        public static DimensionBehaviour[] values() {
            return (DimensionBehaviour[]) a.clone();
        }
    }

    public ConstraintWidget(String str) {
        this.measured = false;
        this.run = new WidgetRun[2];
        this.mHorizontalRun = null;
        this.mVerticalRun = null;
        this.isTerminalWidget = new boolean[]{true, true};
        this.a = true;
        this.b = true;
        this.c = -1;
        this.d = -1;
        this.frame = new WidgetFrame(this);
        this.e = false;
        this.f = false;
        this.g = false;
        this.h = false;
        this.mHorizontalResolution = -1;
        this.mVerticalResolution = -1;
        this.i = 0;
        this.mMatchConstraintDefaultWidth = 0;
        this.mMatchConstraintDefaultHeight = 0;
        this.mResolvedMatchConstraintDefault = new int[2];
        this.mMatchConstraintMinWidth = 0;
        this.mMatchConstraintMaxWidth = 0;
        this.mMatchConstraintPercentWidth = 1.0f;
        this.mMatchConstraintMinHeight = 0;
        this.mMatchConstraintMaxHeight = 0;
        this.mMatchConstraintPercentHeight = 1.0f;
        this.j = -1;
        this.k = 1.0f;
        this.l = new int[]{Integer.MAX_VALUE, Integer.MAX_VALUE};
        this.mCircleConstraintAngle = Float.NaN;
        this.m = false;
        this.o = false;
        this.p = 0;
        this.q = 0;
        this.mLeft = new ConstraintAnchor(this, ConstraintAnchor.Type.LEFT);
        this.mTop = new ConstraintAnchor(this, ConstraintAnchor.Type.TOP);
        this.mRight = new ConstraintAnchor(this, ConstraintAnchor.Type.RIGHT);
        this.mBottom = new ConstraintAnchor(this, ConstraintAnchor.Type.BOTTOM);
        this.mBaseline = new ConstraintAnchor(this, ConstraintAnchor.Type.BASELINE);
        this.r = new ConstraintAnchor(this, ConstraintAnchor.Type.CENTER_X);
        this.s = new ConstraintAnchor(this, ConstraintAnchor.Type.CENTER_Y);
        ConstraintAnchor constraintAnchor = new ConstraintAnchor(this, ConstraintAnchor.Type.CENTER);
        this.mCenter = constraintAnchor;
        this.mListAnchors = new ConstraintAnchor[]{this.mLeft, this.mRight, this.mTop, this.mBottom, this.mBaseline, constraintAnchor};
        this.mAnchors = new ArrayList<>();
        this.t = new boolean[2];
        DimensionBehaviour dimensionBehaviour = DimensionBehaviour.FIXED;
        this.mListDimensionBehaviors = new DimensionBehaviour[]{dimensionBehaviour, dimensionBehaviour};
        this.mParent = null;
        this.u = 0;
        this.v = 0;
        this.mDimensionRatio = qf.HUE_RED;
        this.mDimensionRatioSide = -1;
        this.mX = 0;
        this.mY = 0;
        this.mOffsetX = 0;
        this.mOffsetY = 0;
        this.w = 0;
        float f = DEFAULT_BIAS;
        this.x = f;
        this.y = f;
        this.A = 0;
        this.B = 0;
        this.C = false;
        this.D = null;
        this.E = null;
        this.F = 0;
        this.G = 0;
        this.mWeight = new float[]{-1.0f, -1.0f};
        this.mListNextMatchConstraintsWidget = new ConstraintWidget[]{null, null};
        this.mNextChainWidget = new ConstraintWidget[]{null, null};
        this.H = null;
        this.I = null;
        this.horizontalGroup = -1;
        this.verticalGroup = -1;
        a();
        setDebugName(str);
    }

    public static void d(StringBuilder sb, String str, ConstraintAnchor constraintAnchor) {
        if (constraintAnchor.mTarget == null) {
            return;
        }
        sb.append(str);
        sb.append(" : [ '");
        sb.append(constraintAnchor.mTarget);
        sb.append("',");
        sb.append(constraintAnchor.mMargin);
        sb.append(",");
        sb.append(constraintAnchor.d);
        sb.append(",");
        sb.append(" ] ,\n");
    }

    public static void e(int i, int i2, String str, StringBuilder sb) {
        if (i == i2) {
            return;
        }
        sb.append(str);
        sb.append(" :   ");
        sb.append(i);
        sb.append(",\n");
    }

    public static void f(StringBuilder sb, String str, float f, float f2) {
        if (f == f2) {
            return;
        }
        sb.append(str);
        sb.append(" :   ");
        sb.append(f);
        sb.append(",\n");
    }

    public static void g(StringBuilder sb, String str, float f, int i) {
        if (f == qf.HUE_RED) {
            return;
        }
        sb.append(str);
        sb.append(" :  [");
        sb.append(f);
        sb.append(",");
        sb.append(i);
        sb.append("");
        sb.append("],\n");
    }

    public static void h(StringBuilder sb, String str, int i, int i2, int i3, int i4, int i5, int i6, float f, float f2) {
        sb.append(str);
        sb.append(" :  {\n");
        e(i, Integer.MIN_VALUE, "size", sb);
        e(i2, 0, "min", sb);
        e(i3, Integer.MAX_VALUE, "max", sb);
        e(i5, 0, "matchMin", sb);
        e(i6, 0, "matchDef", sb);
        e(i6, 1, "matchPercent", sb);
        f(sb, "matchConstraintPercent", f, 1.0f);
        f(sb, "weight", f2, 1.0f);
        e(i4, 1, "override", sb);
        sb.append("},\n");
    }

    public final void a() {
        this.mAnchors.add(this.mLeft);
        this.mAnchors.add(this.mTop);
        this.mAnchors.add(this.mRight);
        this.mAnchors.add(this.mBottom);
        this.mAnchors.add(this.r);
        this.mAnchors.add(this.s);
        this.mAnchors.add(this.mCenter);
        this.mAnchors.add(this.mBaseline);
    }

    public void addChildrenToSolverByDependency(ConstraintWidgetContainer constraintWidgetContainer, LinearSystem linearSystem, HashSet<ConstraintWidget> hashSet, int i, boolean z) {
        if (z) {
            if (!hashSet.contains(this)) {
                return;
            }
            Optimizer.a(constraintWidgetContainer, linearSystem, this);
            hashSet.remove(this);
            addToSolver(linearSystem, constraintWidgetContainer.optimizeFor(64));
        }
        if (i == 0) {
            HashSet<ConstraintAnchor> dependents = this.mLeft.getDependents();
            if (dependents != null) {
                Iterator<ConstraintAnchor> it = dependents.iterator();
                while (it.hasNext()) {
                    it.next().mOwner.addChildrenToSolverByDependency(constraintWidgetContainer, linearSystem, hashSet, i, true);
                }
            }
            HashSet<ConstraintAnchor> dependents2 = this.mRight.getDependents();
            if (dependents2 != null) {
                Iterator<ConstraintAnchor> it2 = dependents2.iterator();
                while (it2.hasNext()) {
                    it2.next().mOwner.addChildrenToSolverByDependency(constraintWidgetContainer, linearSystem, hashSet, i, true);
                }
                return;
            }
            return;
        }
        HashSet<ConstraintAnchor> dependents3 = this.mTop.getDependents();
        if (dependents3 != null) {
            Iterator<ConstraintAnchor> it3 = dependents3.iterator();
            while (it3.hasNext()) {
                it3.next().mOwner.addChildrenToSolverByDependency(constraintWidgetContainer, linearSystem, hashSet, i, true);
            }
        }
        HashSet<ConstraintAnchor> dependents4 = this.mBottom.getDependents();
        if (dependents4 != null) {
            Iterator<ConstraintAnchor> it4 = dependents4.iterator();
            while (it4.hasNext()) {
                it4.next().mOwner.addChildrenToSolverByDependency(constraintWidgetContainer, linearSystem, hashSet, i, true);
            }
        }
        HashSet<ConstraintAnchor> dependents5 = this.mBaseline.getDependents();
        if (dependents5 != null) {
            Iterator<ConstraintAnchor> it5 = dependents5.iterator();
            while (it5.hasNext()) {
                it5.next().mOwner.addChildrenToSolverByDependency(constraintWidgetContainer, linearSystem, hashSet, i, true);
            }
        }
    }

    /* JADX WARN: Code duplicated, block: B:17:0x0045  */
    /* JADX WARN: Code duplicated, block: B:208:0x033c  */
    /* JADX WARN: Code duplicated, block: B:210:0x0341 A[ADDED_TO_REGION] */
    /* JADX WARN: Code duplicated, block: B:212:0x0346  */
    /* JADX WARN: Code duplicated, block: B:215:0x034b  */
    /* JADX WARN: Code duplicated, block: B:219:0x0355  */
    /* JADX WARN: Code duplicated, block: B:222:0x0361  */
    /* JADX WARN: Code duplicated, block: B:225:0x0367  */
    /* JADX WARN: Code duplicated, block: B:227:0x036a  */
    /* JADX WARN: Code duplicated, block: B:230:0x0383  */
    /* JADX WARN: Code duplicated, block: B:249:0x03cc  */
    /* JADX WARN: Code duplicated, block: B:264:0x046b  */
    /* JADX WARN: Code duplicated, block: B:280:0x04c0  */
    /* JADX WARN: Code duplicated, block: B:283:0x04d2  */
    /* JADX WARN: Code duplicated, block: B:284:0x04d4  */
    /* JADX WARN: Code duplicated, block: B:286:0x04d7  */
    /* JADX WARN: Code duplicated, block: B:308:0x0510  */
    /* JADX WARN: Code duplicated, block: B:310:0x0516  */
    /* JADX WARN: Code duplicated, block: B:312:0x0530  */
    /* JADX WARN: Code duplicated, block: B:314:0x053d  */
    /* JADX WARN: Code duplicated, block: B:316:0x0541  */
    /* JADX WARN: Code duplicated, block: B:317:0x0549  */
    /* JADX WARN: Code duplicated, block: B:323:0x05ae  */
    /* JADX WARN: Code duplicated, block: B:325:0x05b5  */
    /* JADX WARN: Code duplicated, block: B:327:0x05be  */
    /* JADX WARN: Code duplicated, block: B:328:0x05cb  */
    /* JADX WARN: Code duplicated, block: B:329:0x05ce  */
    /* JADX WARN: Code duplicated, block: B:332:0x05e4  */
    /* JADX WARN: Code duplicated, block: B:335:0x060b  */
    /* JADX WARN: Code duplicated, block: B:337:? A[RETURN, SYNTHETIC] */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r18v10 */
    /* JADX WARN: Type inference failed for: r18v26 */
    /* JADX WARN: Type inference failed for: r18v9, types: [boolean] */
    /* JADX WARN: Type inference failed for: r19v0 */
    /* JADX WARN: Type inference failed for: r19v1 */
    /* JADX WARN: Type inference failed for: r19v3, types: [boolean] */
    /* JADX WARN: Type inference failed for: r19v4 */
    /* JADX WARN: Type inference failed for: r20v1 */
    /* JADX WARN: Type inference failed for: r20v2 */
    /* JADX WARN: Type inference failed for: r20v5, types: [boolean] */
    /* JADX WARN: Type inference failed for: r20v7 */
    /* JADX WARN: Type inference failed for: r27v13 */
    /* JADX WARN: Type inference failed for: r27v14 */
    /* JADX WARN: Type inference failed for: r27v15 */
    /* JADX WARN: Type inference failed for: r27v5 */
    /* JADX WARN: Type inference failed for: r27v6, types: [boolean] */
    /* JADX WARN: Type inference failed for: r49v0, types: [androidx.constraintlayout.core.widgets.ConstraintWidget] */
    /* JADX WARN: Type inference failed for: r8v21 */
    /* JADX WARN: Type inference failed for: r8v34 */
    /* JADX WARN: Type inference failed for: r8v35 */
    /* JADX WARN: Type inference failed for: r9v18 */
    /* JADX WARN: Type inference failed for: r9v19, types: [boolean] */
    /* JADX WARN: Type inference failed for: r9v20 */
    public void addToSolver(LinearSystem linearSystem, boolean z) {
        boolean z2;
        boolean z3;
        int i;
        ConstraintWidget constraintWidget;
        ConstraintWidget constraintWidget2;
        boolean zIsInVerticalChain;
        ?? r20;
        boolean[] zArr;
        boolean z4;
        int i2;
        int i3;
        int i4;
        boolean z5;
        int i5;
        boolean z6;
        DimensionBehaviour dimensionBehaviour;
        DimensionBehaviour dimensionBehaviour2;
        boolean z7;
        boolean z8;
        SolverVariable solverVariable;
        boolean z9;
        boolean z10;
        DimensionBehaviour dimensionBehaviour3;
        boolean z11;
        int i6;
        ?? r19;
        boolean z12;
        SolverVariable solverVariable2;
        SolverVariable solverVariable3;
        SolverVariable solverVariable4;
        int i7;
        int i8;
        boolean z13;
        int i9;
        int i10;
        LinearSystem linearSystem2;
        Metrics metrics;
        int i11;
        float f;
        ConstraintAnchor constraintAnchor;
        ?? r27;
        VerticalWidgetRun verticalWidgetRun;
        boolean z14;
        HorizontalWidgetRun horizontalWidgetRun;
        int i12;
        DimensionBehaviour dimensionBehaviour4;
        int i13;
        ?? IsInHorizontalChain;
        HorizontalWidgetRun horizontalWidgetRun2;
        VerticalWidgetRun verticalWidgetRun2;
        LinearSystem linearSystem3 = linearSystem;
        SolverVariable solverVariableCreateObjectVariable = linearSystem3.createObjectVariable(this.mLeft);
        SolverVariable solverVariableCreateObjectVariable2 = linearSystem3.createObjectVariable(this.mRight);
        SolverVariable solverVariableCreateObjectVariable3 = linearSystem3.createObjectVariable(this.mTop);
        SolverVariable solverVariableCreateObjectVariable4 = linearSystem3.createObjectVariable(this.mBottom);
        SolverVariable solverVariableCreateObjectVariable5 = linearSystem3.createObjectVariable(this.mBaseline);
        ConstraintWidget constraintWidget3 = this.mParent;
        if (constraintWidget3 != null) {
            DimensionBehaviour[] dimensionBehaviourArr = constraintWidget3.mListDimensionBehaviors;
            DimensionBehaviour dimensionBehaviour5 = dimensionBehaviourArr[0];
            DimensionBehaviour dimensionBehaviour6 = DimensionBehaviour.WRAP_CONTENT;
            z3 = dimensionBehaviour5 == dimensionBehaviour6;
            z2 = dimensionBehaviourArr[1] == dimensionBehaviour6;
            int i14 = this.i;
            if (i14 == 1) {
                z2 = false;
            } else if (i14 == 2) {
                z3 = false;
            } else if (i14 == 3) {
                z2 = false;
                z3 = false;
            }
        } else {
            z2 = false;
            z3 = false;
        }
        int i15 = this.B;
        boolean[] zArr2 = this.t;
        if (i15 != 8 || this.C || hasDependencies() || zArr2[0] || zArr2[1]) {
            boolean z15 = this.e;
            if (z15 || this.f) {
                boolean z16 = this.b;
                if (z15) {
                    linearSystem3.addEquality(solverVariableCreateObjectVariable, this.mX);
                    i = 1;
                    linearSystem3.addEquality(solverVariableCreateObjectVariable2, this.mX + this.u);
                    if (z3 && (constraintWidget2 = this.mParent) != null) {
                        if (z16) {
                            ConstraintWidgetContainer constraintWidgetContainer = (ConstraintWidgetContainer) constraintWidget2;
                            constraintWidgetContainer.addHorizontalWrapMinVariable(this.mLeft);
                            constraintWidgetContainer.addHorizontalWrapMaxVariable(this.mRight);
                        } else {
                            linearSystem3.addGreaterThan(linearSystem3.createObjectVariable(constraintWidget2.mRight), solverVariableCreateObjectVariable2, 0, 5);
                        }
                    }
                } else {
                    i = 1;
                }
                if (this.f) {
                    linearSystem3.addEquality(solverVariableCreateObjectVariable3, this.mY);
                    linearSystem3.addEquality(solverVariableCreateObjectVariable4, this.mY + this.v);
                    if (this.mBaseline.hasDependents()) {
                        linearSystem3.addEquality(solverVariableCreateObjectVariable5, this.mY + this.w);
                    }
                    if (z2 && (constraintWidget = this.mParent) != null) {
                        if (z16) {
                            ConstraintWidgetContainer constraintWidgetContainer2 = (ConstraintWidgetContainer) constraintWidget;
                            ConstraintAnchor constraintAnchor2 = this.mTop;
                            WeakReference weakReference = constraintWidgetContainer2.T;
                            if (weakReference == null || weakReference.get() == null || constraintAnchor2.getFinalValue() > ((ConstraintAnchor) constraintWidgetContainer2.T.get()).getFinalValue()) {
                                constraintWidgetContainer2.T = new WeakReference(constraintAnchor2);
                            }
                            ConstraintAnchor constraintAnchor3 = this.mBottom;
                            WeakReference weakReference2 = constraintWidgetContainer2.V;
                            if (weakReference2 == null || weakReference2.get() == null || constraintAnchor3.getFinalValue() > ((ConstraintAnchor) constraintWidgetContainer2.V.get()).getFinalValue()) {
                                constraintWidgetContainer2.V = new WeakReference(constraintAnchor3);
                            }
                        } else {
                            linearSystem3.addGreaterThan(linearSystem3.createObjectVariable(constraintWidget.mBottom), solverVariableCreateObjectVariable4, 0, 5);
                        }
                    }
                }
                if (this.e && this.f) {
                    this.e = false;
                    this.f = false;
                    return;
                }
            } else {
                i = 1;
            }
            Metrics metrics2 = LinearSystem.sMetrics;
            boolean z17 = false;
            boolean z18 = z3;
            if (metrics2 != null) {
                metrics2.widgets++;
            }
            if (z && (horizontalWidgetRun2 = this.mHorizontalRun) != null && (verticalWidgetRun2 = this.mVerticalRun) != null) {
                DependencyNode dependencyNode = horizontalWidgetRun2.start;
                if (dependencyNode.resolved && horizontalWidgetRun2.end.resolved && verticalWidgetRun2.start.resolved && verticalWidgetRun2.end.resolved) {
                    if (metrics2 != null) {
                        metrics2.graphSolved++;
                    }
                    linearSystem3.addEquality(solverVariableCreateObjectVariable, dependencyNode.value);
                    linearSystem3.addEquality(solverVariableCreateObjectVariable2, this.mHorizontalRun.end.value);
                    linearSystem3.addEquality(solverVariableCreateObjectVariable3, this.mVerticalRun.start.value);
                    linearSystem3.addEquality(solverVariableCreateObjectVariable4, this.mVerticalRun.end.value);
                    linearSystem3.addEquality(solverVariableCreateObjectVariable5, this.mVerticalRun.baseline.value);
                    if (this.mParent != null) {
                        if (z18 && this.isTerminalWidget[0] && !isInHorizontalChain()) {
                            linearSystem3.addGreaterThan(linearSystem3.createObjectVariable(this.mParent.mRight), solverVariableCreateObjectVariable2, 0, 8);
                        }
                        if (z2 && this.isTerminalWidget[i] && !isInVerticalChain()) {
                            z17 = false;
                            linearSystem3.addGreaterThan(linearSystem3.createObjectVariable(this.mParent.mBottom), solverVariableCreateObjectVariable4, 0, 8);
                        } else {
                            z17 = false;
                        }
                    }
                    this.e = z17;
                    this.f = z17;
                    return;
                }
            }
            if (metrics2 != null) {
                metrics2.linearSolved++;
            }
            if (this.mParent != null) {
                if (c(0)) {
                    ((ConstraintWidgetContainer) this.mParent).i(this, 0);
                    int i16 = i;
                    i13 = i16 == true ? 1 : 0;
                    IsInHorizontalChain = i16;
                } else {
                    i13 = i;
                    IsInHorizontalChain = isInHorizontalChain();
                }
                if (c(i13)) {
                    ((ConstraintWidgetContainer) this.mParent).i(this, i13);
                    zIsInVerticalChain = true;
                } else {
                    zIsInVerticalChain = isInVerticalChain();
                }
                if (IsInHorizontalChain == 0 && z18 && this.B != 8 && this.mLeft.mTarget == null && this.mRight.mTarget == null) {
                    linearSystem3.addGreaterThan(linearSystem3.createObjectVariable(this.mParent.mRight), solverVariableCreateObjectVariable2, 0, 1);
                }
                if (!zIsInVerticalChain && z2 && this.B != 8 && this.mTop.mTarget == null && this.mBottom.mTarget == null && this.mBaseline == null) {
                    linearSystem3.addGreaterThan(linearSystem3.createObjectVariable(this.mParent.mBottom), solverVariableCreateObjectVariable4, 0, 1);
                }
                r20 = IsInHorizontalChain;
            } else {
                zIsInVerticalChain = false;
                r20 = 0;
            }
            int i17 = this.u;
            int i18 = this.mMinWidth;
            if (i17 >= i18) {
                i18 = i17;
            }
            int i19 = this.v;
            int i20 = this.mMinHeight;
            if (i19 >= i20) {
                i20 = i19;
            }
            DimensionBehaviour[] dimensionBehaviourArr2 = this.mListDimensionBehaviors;
            SolverVariable solverVariable5 = solverVariableCreateObjectVariable3;
            DimensionBehaviour dimensionBehaviour7 = dimensionBehaviourArr2[0];
            DimensionBehaviour dimensionBehaviour8 = DimensionBehaviour.MATCH_CONSTRAINT;
            boolean z19 = dimensionBehaviour7 != dimensionBehaviour8;
            DimensionBehaviour dimensionBehaviour9 = dimensionBehaviourArr2[1];
            boolean z20 = zIsInVerticalChain;
            boolean z21 = dimensionBehaviour9 != dimensionBehaviour8;
            int i21 = i18;
            int i22 = this.mDimensionRatioSide;
            this.j = i22;
            float f2 = this.mDimensionRatio;
            this.k = f2;
            float f3 = f2;
            int i23 = this.mMatchConstraintDefaultWidth;
            int i24 = this.mMatchConstraintDefaultHeight;
            if (f3 > qf.HUE_RED) {
                zArr = zArr2;
                if (this.B != 8) {
                    i3 = (dimensionBehaviour7 == dimensionBehaviour8 && i23 == 0) ? 3 : i23;
                    int i25 = (dimensionBehaviour9 == dimensionBehaviour8 && i24 == 0) ? 3 : i24;
                    if (dimensionBehaviour7 == dimensionBehaviour8 && dimensionBehaviour9 == dimensionBehaviour8) {
                        dimensionBehaviour4 = dimensionBehaviour9;
                        if (i3 == 3 && i25 == 3) {
                            z4 = z18;
                            setupDimensionRatio(z4, z2, z19, z21);
                        }
                        i2 = i20;
                        solverVariable5 = solverVariable5;
                        z5 = true;
                        i4 = i25;
                        int[] iArr = this.mResolvedMatchConstraintDefault;
                        iArr[0] = i3;
                        iArr[1] = i4;
                        if (z5) {
                            int i26 = this.j;
                            i5 = -1;
                            boolean z22 = i26 != 0 || i26 == -1;
                            if (z5 || !((i12 = this.j) == 1 || i12 == i5)) {
                                z6 = false;
                            } else {
                                z6 = true;
                            }
                            dimensionBehaviour = this.mListDimensionBehaviors[0];
                            dimensionBehaviour2 = DimensionBehaviour.WRAP_CONTENT;
                            if (dimensionBehaviour == dimensionBehaviour2 || !(this instanceof ConstraintWidgetContainer)) {
                                z7 = false;
                            } else {
                                z7 = true;
                            }
                            if (z7) {
                                i21 = 0;
                            }
                            z8 = !this.mCenter.isConnected();
                            boolean z23 = zArr[0];
                            boolean z24 = zArr[1];
                            if (this.mHorizontalResolution != 2 || this.e) {
                                solverVariable = solverVariable5;
                                z9 = z8;
                                z10 = z2;
                                dimensionBehaviour3 = dimensionBehaviour2;
                                z11 = z4;
                                i6 = i3;
                                r19 = r20;
                                z12 = z20;
                            } else {
                                if (z && (horizontalWidgetRun = this.mHorizontalRun) != null) {
                                    DependencyNode dependencyNode2 = horizontalWidgetRun.start;
                                    if (dependencyNode2.resolved && horizontalWidgetRun.end.resolved) {
                                        if (z) {
                                            linearSystem3.addEquality(solverVariableCreateObjectVariable, dependencyNode2.value);
                                            linearSystem3.addEquality(solverVariableCreateObjectVariable2, this.mHorizontalRun.end.value);
                                            if (this.mParent != null && z4 && this.isTerminalWidget[0] && !isInHorizontalChain()) {
                                                linearSystem3.addGreaterThan(linearSystem3.createObjectVariable(this.mParent.mRight), solverVariableCreateObjectVariable2, 0, 8);
                                            }
                                        }
                                        solverVariable = solverVariable5;
                                        z9 = z8;
                                        z10 = z2;
                                        dimensionBehaviour3 = dimensionBehaviour2;
                                        z11 = z4;
                                        i6 = i3;
                                        r19 = r20;
                                        z12 = z20;
                                    }
                                }
                                ConstraintWidget constraintWidget4 = this.mParent;
                                SolverVariable solverVariableCreateObjectVariable6 = constraintWidget4 != null ? linearSystem3.createObjectVariable(constraintWidget4.mRight) : null;
                                ConstraintWidget constraintWidget5 = this.mParent;
                                SolverVariable solverVariableCreateObjectVariable7 = constraintWidget5 != null ? linearSystem3.createObjectVariable(constraintWidget5.mLeft) : null;
                                boolean z25 = this.isTerminalWidget[0];
                                DimensionBehaviour[] dimensionBehaviourArr3 = this.mListDimensionBehaviors;
                                DimensionBehaviour dimensionBehaviour10 = dimensionBehaviourArr3[0];
                                z11 = z4;
                                ConstraintAnchor constraintAnchor4 = this.mLeft;
                                ConstraintAnchor constraintAnchor5 = this.mRight;
                                SolverVariable solverVariable6 = solverVariable5;
                                z10 = z2;
                                SolverVariable solverVariable7 = solverVariableCreateObjectVariable6;
                                int i27 = this.mX;
                                int i28 = this.mMinWidth;
                                int i29 = this.l[0];
                                float f4 = this.x;
                                boolean z26 = dimensionBehaviourArr3[1] == dimensionBehaviour8;
                                i6 = i3;
                                ?? r110 = r20;
                                z12 = z20;
                                int i30 = i21;
                                dimensionBehaviour3 = dimensionBehaviour2;
                                solverVariable = solverVariable6;
                                boolean z27 = z8;
                                linearSystem3 = linearSystem;
                                b(linearSystem3, true, z11, z10, z25, solverVariableCreateObjectVariable7, solverVariable7, dimensionBehaviour10, z7, constraintAnchor4, constraintAnchor5, i27, i30, i28, i29, f4, z22, z26, r110, z12, z23, i6, i4, this.mMatchConstraintMinWidth, this.mMatchConstraintMaxWidth, this.mMatchConstraintPercentWidth, z27);
                                r19 = r110;
                                z9 = z27;
                            }
                            if (z || (verticalWidgetRun = this.mVerticalRun) == null) {
                                solverVariable2 = solverVariable;
                                solverVariable3 = 
                                /*  JADX ERROR: Method code generation error
                                    jadx.core.utils.exceptions.CodegenException: Error generate insn: 0x04c2: MOVE (r6v10 'solverVariable3' androidx.constraintlayout.core.SolverVariable) = (r24v0 androidx.constraintlayout.core.SolverVariable) (LINE:1219) in method: androidx.constraintlayout.core.widgets.ConstraintWidget.addToSolver(androidx.constraintlayout.core.LinearSystem, boolean):void, file: classes.dex
                                    	at jadx.core.codegen.InsnGen.makeInsn(InsnGen.java:310)
                                    	at jadx.core.codegen.InsnGen.makeInsn(InsnGen.java:273)
                                    	at jadx.core.codegen.RegionGen.makeSimpleBlock(RegionGen.java:94)
                                    	at jadx.core.dex.nodes.IBlock.generate(IBlock.java:15)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.dex.regions.Region.generate(Region.java:35)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.codegen.RegionGen.makeRegionIndent(RegionGen.java:83)
                                    	at jadx.core.codegen.RegionGen.makeIf(RegionGen.java:126)
                                    	at jadx.core.dex.regions.conditions.IfRegion.generate(IfRegion.java:90)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.dex.regions.Region.generate(Region.java:35)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.codegen.RegionGen.makeRegionIndent(RegionGen.java:83)
                                    	at jadx.core.codegen.RegionGen.makeIf(RegionGen.java:126)
                                    	at jadx.core.dex.regions.conditions.IfRegion.generate(IfRegion.java:90)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.dex.regions.Region.generate(Region.java:35)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.dex.regions.Region.generate(Region.java:35)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.codegen.RegionGen.makeRegionIndent(RegionGen.java:83)
                                    	at jadx.core.codegen.RegionGen.makeIf(RegionGen.java:126)
                                    	at jadx.core.dex.regions.conditions.IfRegion.generate(IfRegion.java:90)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.dex.regions.Region.generate(Region.java:35)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.dex.regions.Region.generate(Region.java:35)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.codegen.RegionGen.makeRegionIndent(RegionGen.java:83)
                                    	at jadx.core.codegen.RegionGen.makeIf(RegionGen.java:126)
                                    	at jadx.core.dex.regions.conditions.IfRegion.generate(IfRegion.java:90)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.dex.regions.Region.generate(Region.java:35)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.codegen.RegionGen.makeRegionIndent(RegionGen.java:83)
                                    	at jadx.core.codegen.RegionGen.makeIf(RegionGen.java:126)
                                    	at jadx.core.dex.regions.conditions.IfRegion.generate(IfRegion.java:90)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.dex.regions.Region.generate(Region.java:35)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.dex.regions.Region.generate(Region.java:35)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.codegen.RegionGen.makeRegionIndent(RegionGen.java:83)
                                    	at jadx.core.codegen.RegionGen.makeIf(RegionGen.java:126)
                                    	at jadx.core.dex.regions.conditions.IfRegion.generate(IfRegion.java:90)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.dex.regions.Region.generate(Region.java:35)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.dex.regions.Region.generate(Region.java:35)
                                    	at jadx.core.codegen.RegionGen.makeRegion(RegionGen.java:66)
                                    	at jadx.core.codegen.MethodGen.addRegionInsns(MethodGen.java:291)
                                    	at jadx.core.codegen.MethodGen.addInstructions(MethodGen.java:270)
                                    	at jadx.core.codegen.ClassGen.addMethodCode(ClassGen.java:420)
                                    	at jadx.core.codegen.ClassGen.addMethod(ClassGen.java:345)
                                    	at jadx.core.codegen.ClassGen.lambda$addInnerClsAndMethods$2(ClassGen.java:299)
                                    	at java.base/java.util.stream.ForEachOps$ForEachOp$OfRef.accept(Unknown Source)
                                    	at java.base/java.util.ArrayList.forEach(Unknown Source)
                                    	at java.base/java.util.stream.SortedOps$RefSortingSink.end(Unknown Source)
                                    	at java.base/java.util.stream.Sink$ChainedReference.end(Unknown Source)
                                    	at java.base/java.util.stream.ReferencePipeline$7$1FlatMap.end(Unknown Source)
                                    	at java.base/java.util.stream.AbstractPipeline.copyInto(Unknown Source)
                                    	at java.base/java.util.stream.AbstractPipeline.wrapAndCopyInto(Unknown Source)
                                    	at java.base/java.util.stream.ForEachOps$ForEachOp.evaluateSequential(Unknown Source)
                                    	at java.base/java.util.stream.ForEachOps$ForEachOp$OfRef.evaluateSequential(Unknown Source)
                                    	at java.base/java.util.stream.AbstractPipeline.evaluate(Unknown Source)
                                    	at java.base/java.util.stream.ReferencePipeline.forEach(Unknown Source)
                                    	at jadx.core.codegen.ClassGen.addInnerClsAndMethods(ClassGen.java:295)
                                    	at jadx.core.codegen.ClassGen.addClassBody(ClassGen.java:284)
                                    	at jadx.core.codegen.ClassGen.addClassBody(ClassGen.java:268)
                                    	at jadx.core.codegen.ClassGen.addClassCode(ClassGen.java:160)
                                    	at jadx.core.codegen.ClassGen.makeClass(ClassGen.java:104)
                                    	at jadx.core.codegen.CodeGen.wrapCodeGen(CodeGen.java:45)
                                    	at jadx.core.codegen.CodeGen.generateJavaCode(CodeGen.java:34)
                                    	at jadx.core.codegen.CodeGen.generate(CodeGen.java:22)
                                    	at jadx.core.ProcessClass.process(ProcessClass.java:89)
                                    	at jadx.core.ProcessClass.generateCode(ProcessClass.java:127)
                                    	at jadx.core.dex.nodes.ClassNode.generateClassCode(ClassNode.java:414)
                                    	at jadx.core.dex.nodes.ClassNode.decompile(ClassNode.java:402)
                                    	at jadx.core.dex.nodes.ClassNode.getCode(ClassNode.java:352)
                                    Caused by: jadx.core.utils.exceptions.JadxRuntimeException: Code variable not set in r24v0 androidx.constraintlayout.core.SolverVariable
                                    	at jadx.core.dex.instructions.args.SSAVar.getCodeVar(SSAVar.java:236)
                                    */
                                /*
                                    Method dump skipped, instruction units count: 1564
                                    To view this dump change 'Code comments level' option to 'DEBUG'
                                */
                                throw new UnsupportedOperationException("Method not decompiled: androidx.constraintlayout.core.widgets.ConstraintWidget.addToSolver(androidx.constraintlayout.core.LinearSystem, boolean):void");
                            }

                            public boolean allowedInBarrier() {
                                return this.B != 8;
                            }

                            /* JADX WARN: Code duplicated, block: B:295:0x0481 A[PHI: r0
  0x0481: PHI (r0v18 int) = (r0v17 int), (r0v22 int), (r0v22 int), (r0v22 int) binds: [B:288:0x0471, B:290:0x0477, B:291:0x0479, B:293:0x047d] A[DONT_GENERATE, DONT_INLINE]] */
                            /* JADX WARN: Code duplicated, block: B:345:0x0513  */
                            public final void b(LinearSystem linearSystem, boolean z, boolean z2, boolean z3, boolean z4, SolverVariable solverVariable, SolverVariable solverVariable2, DimensionBehaviour dimensionBehaviour, boolean z5, ConstraintAnchor constraintAnchor, ConstraintAnchor constraintAnchor2, int i, int i2, int i3, int i4, float f, boolean z6, boolean z7, boolean z8, boolean z9, boolean z10, int i5, int i6, int i7, int i8, float f2, boolean z11) {
                                boolean z12;
                                boolean z13;
                                boolean z14;
                                int iMin;
                                int i9;
                                SolverVariable solverVariable3;
                                boolean z15;
                                boolean z16;
                                int i10;
                                int i11;
                                SolverVariable solverVariableCreateObjectVariable;
                                SolverVariable solverVariableCreateObjectVariable2;
                                boolean z17;
                                ConstraintAnchor constraintAnchor3;
                                int i12;
                                int i13;
                                boolean z18;
                                boolean z19;
                                boolean z20;
                                boolean z21;
                                SolverVariable solverVariable4;
                                ConstraintWidget constraintWidget;
                                boolean z22;
                                int iMin2;
                                int i14;
                                boolean z23;
                                int i15;
                                int i16;
                                int i17;
                                boolean z24;
                                int i18;
                                int i19;
                                int i20;
                                boolean z25;
                                int i21;
                                linearSystem = linearSystem;
                                SolverVariable solverVariableCreateObjectVariable3 = linearSystem.createObjectVariable(constraintAnchor);
                                SolverVariable solverVariableCreateObjectVariable4 = linearSystem.createObjectVariable(constraintAnchor2);
                                SolverVariable solverVariableCreateObjectVariable5 = linearSystem.createObjectVariable(constraintAnchor.getTarget());
                                SolverVariable solverVariableCreateObjectVariable6 = linearSystem.createObjectVariable(constraintAnchor2.getTarget());
                                if (LinearSystem.getMetrics() != null) {
                                    LinearSystem.getMetrics().nonresolvedWidgets++;
                                }
                                boolean zIsConnected = constraintAnchor.isConnected();
                                boolean zIsConnected2 = constraintAnchor2.isConnected();
                                boolean zIsConnected3 = this.mCenter.isConnected();
                                int i22 = zIsConnected2 ? (zIsConnected ? 1 : 0) + 1 : zIsConnected ? 1 : 0;
                                if (zIsConnected3) {
                                    i22++;
                                }
                                int i23 = z6 ? 3 : i5;
                                SolverVariable solverVariable5 = solverVariableCreateObjectVariable6;
                                int iOrdinal = dimensionBehaviour.ordinal();
                                boolean z26 = (iOrdinal == 0 || iOrdinal == 1 || iOrdinal != 2 || i23 == 4) ? false : true;
                                int i24 = this.c;
                                if (i24 == -1 || !z) {
                                    i24 = i2;
                                    z12 = z26;
                                } else {
                                    this.c = -1;
                                    z12 = false;
                                }
                                int i25 = this.d;
                                if (i25 == -1 || z) {
                                    z13 = z12;
                                } else {
                                    this.d = -1;
                                    i24 = i25;
                                    z13 = false;
                                }
                                int i26 = i24;
                                if (this.B == 8) {
                                    z14 = false;
                                    iMin = 0;
                                } else {
                                    z14 = z13;
                                    iMin = i26;
                                }
                                if (z11) {
                                    if (!zIsConnected && !zIsConnected2 && !zIsConnected3) {
                                        linearSystem.addEquality(solverVariableCreateObjectVariable3, i);
                                    } else if (zIsConnected && !zIsConnected2) {
                                        i9 = 8;
                                        linearSystem.addEquality(solverVariableCreateObjectVariable3, solverVariableCreateObjectVariable5, constraintAnchor.getMargin(), 8);
                                    }
                                    i9 = 8;
                                } else {
                                    i9 = 8;
                                }
                                if (z14 == 0) {
                                    if (z5) {
                                        linearSystem.addEquality(solverVariableCreateObjectVariable4, solverVariableCreateObjectVariable3, 0, 3);
                                        if (i3 > 0) {
                                            linearSystem.addGreaterThan(solverVariableCreateObjectVariable4, solverVariableCreateObjectVariable3, i3, 8);
                                        }
                                        if (i4 < Integer.MAX_VALUE) {
                                            linearSystem.addLowerThan(solverVariableCreateObjectVariable4, solverVariableCreateObjectVariable3, i4, 8);
                                        }
                                    } else {
                                        linearSystem.addEquality(solverVariableCreateObjectVariable4, solverVariableCreateObjectVariable3, iMin, i9);
                                    }
                                    i11 = i8;
                                    solverVariable3 = solverVariableCreateObjectVariable4;
                                    i22 = i22 == true ? 1 : 0;
                                    solverVariable5 = solverVariable5;
                                    z15 = z14;
                                    z16 = z4;
                                    i10 = i7;
                                } else if (i22 == 2 || z6 || !(i23 == 1 || i23 == 0)) {
                                    int i27 = i7 == -2 ? iMin : i7;
                                    int i28 = i8 == -2 ? iMin : i8;
                                    if (iMin > 0 && i23 != 1) {
                                        iMin = 0;
                                    }
                                    if (i27 > 0) {
                                        linearSystem.addGreaterThan(solverVariableCreateObjectVariable4, solverVariableCreateObjectVariable3, i27, 8);
                                        iMin = Math.max(iMin, i27);
                                    }
                                    if (i28 > 0) {
                                        if (!z2 || i23 != 1) {
                                            linearSystem.addLowerThan(solverVariableCreateObjectVariable4, solverVariableCreateObjectVariable3, i28, 8);
                                        }
                                        iMin = Math.min(iMin, i28);
                                    }
                                    if (i23 == 1) {
                                        if (z2) {
                                            linearSystem.addEquality(solverVariableCreateObjectVariable4, solverVariableCreateObjectVariable3, iMin, 8);
                                        } else if (z8) {
                                            linearSystem.addEquality(solverVariableCreateObjectVariable4, solverVariableCreateObjectVariable3, iMin, 5);
                                            linearSystem.addLowerThan(solverVariableCreateObjectVariable4, solverVariableCreateObjectVariable3, iMin, 8);
                                        } else {
                                            linearSystem.addEquality(solverVariableCreateObjectVariable4, solverVariableCreateObjectVariable3, iMin, 5);
                                            linearSystem.addLowerThan(solverVariableCreateObjectVariable4, solverVariableCreateObjectVariable3, iMin, 8);
                                        }
                                        solverVariable3 = solverVariableCreateObjectVariable4;
                                        solverVariable5 = solverVariable5;
                                        z15 = z14;
                                        z16 = z4;
                                        i10 = i27;
                                        i11 = i28;
                                        i22 = i22 == true ? 1 : 0;
                                    } else {
                                        if (i23 == 2) {
                                            ConstraintAnchor.Type type = constraintAnchor.getType();
                                            ConstraintAnchor.Type type2 = ConstraintAnchor.Type.TOP;
                                            if (type == type2 || constraintAnchor.getType() == ConstraintAnchor.Type.BOTTOM) {
                                                solverVariableCreateObjectVariable = linearSystem.createObjectVariable(this.mParent.getAnchor(type2));
                                                solverVariableCreateObjectVariable2 = linearSystem.createObjectVariable(this.mParent.getAnchor(ConstraintAnchor.Type.BOTTOM));
                                            } else {
                                                solverVariableCreateObjectVariable = linearSystem.createObjectVariable(this.mParent.getAnchor(ConstraintAnchor.Type.LEFT));
                                                solverVariableCreateObjectVariable2 = linearSystem.createObjectVariable(this.mParent.getAnchor(ConstraintAnchor.Type.RIGHT));
                                            }
                                            SolverVariable solverVariable6 = solverVariableCreateObjectVariable2;
                                            solverVariable3 = solverVariableCreateObjectVariable4;
                                            linearSystem.addConstraint(linearSystem.createRow().createRowDimensionRatio(solverVariable3, solverVariableCreateObjectVariable3, solverVariable6, solverVariableCreateObjectVariable, f2));
                                            if (z2) {
                                                z14 = false;
                                            }
                                            z16 = z4;
                                            z15 = z14;
                                        } else {
                                            solverVariable3 = solverVariableCreateObjectVariable4;
                                            z15 = z14;
                                            z16 = true;
                                        }
                                        i10 = i27;
                                        i11 = i28;
                                    }
                                } else {
                                    int iMax = Math.max(i7, iMin);
                                    if (i8 > 0) {
                                        iMax = Math.min(i8, iMax);
                                    }
                                    linearSystem.addEquality(solverVariableCreateObjectVariable4, solverVariableCreateObjectVariable3, iMax, 8);
                                    i10 = i7;
                                    i11 = i8;
                                    solverVariable3 = solverVariableCreateObjectVariable4;
                                    i22 = i22 == true ? 1 : 0;
                                    solverVariable5 = solverVariable5;
                                    z15 = false;
                                    z16 = z4;
                                }
                                if (!z11 || z8) {
                                    if (i22 < 2 && z2 && z16) {
                                        linearSystem.addGreaterThan(solverVariableCreateObjectVariable3, solverVariable, 0, 8);
                                        boolean z27 = z || this.mBaseline.mTarget == null;
                                        if (z || (constraintAnchor3 = this.mBaseline.mTarget) == null) {
                                            z17 = z27;
                                        } else {
                                            ConstraintWidget constraintWidget2 = constraintAnchor3.mOwner;
                                            if (constraintWidget2.mDimensionRatio != qf.HUE_RED) {
                                                DimensionBehaviour[] dimensionBehaviourArr = constraintWidget2.mListDimensionBehaviors;
                                                DimensionBehaviour dimensionBehaviour2 = dimensionBehaviourArr[0];
                                                DimensionBehaviour dimensionBehaviour3 = DimensionBehaviour.MATCH_CONSTRAINT;
                                                if (dimensionBehaviour2 == dimensionBehaviour3 && dimensionBehaviourArr[1] == dimensionBehaviour3) {
                                                    z17 = true;
                                                } else {
                                                    z17 = false;
                                                }
                                            } else {
                                                z17 = false;
                                            }
                                        }
                                        if (z17) {
                                            linearSystem.addGreaterThan(solverVariable2, solverVariable3, 0, 8);
                                            return;
                                        }
                                        return;
                                    }
                                    return;
                                }
                                if (!zIsConnected && !zIsConnected2 && !zIsConnected3) {
                                    i15 = 5;
                                    z22 = z2;
                                    i21 = i15;
                                } else if (!zIsConnected || zIsConnected2) {
                                    if (zIsConnected || !zIsConnected2) {
                                        if (zIsConnected && zIsConnected2) {
                                            ConstraintWidget constraintWidget3 = constraintAnchor.mTarget.mOwner;
                                            ConstraintWidget constraintWidget4 = constraintAnchor2.mTarget.mOwner;
                                            ConstraintWidget parent = getParent();
                                            int i29 = 6;
                                            if (z15) {
                                                if (i23 == 0) {
                                                    if (i11 != 0 || i10 != 0) {
                                                        z20 = false;
                                                        i20 = 5;
                                                        i12 = 5;
                                                        z25 = true;
                                                        z19 = true;
                                                    } else if (solverVariableCreateObjectVariable5.isFinalValue && solverVariable5.isFinalValue) {
                                                        linearSystem.addEquality(solverVariableCreateObjectVariable3, solverVariableCreateObjectVariable5, constraintAnchor.getMargin(), 8);
                                                        linearSystem.addEquality(solverVariable3, solverVariable5, -constraintAnchor2.getMargin(), 8);
                                                        return;
                                                    } else {
                                                        z25 = false;
                                                        z19 = false;
                                                        i20 = 8;
                                                        i12 = 8;
                                                        z20 = true;
                                                    }
                                                    if ((constraintWidget3 instanceof Barrier) || (constraintWidget4 instanceof Barrier)) {
                                                        i12 = 4;
                                                    }
                                                    z18 = z25;
                                                    i13 = i20;
                                                    solverVariableCreateObjectVariable5 = solverVariableCreateObjectVariable5;
                                                    i29 = 6;
                                                } else {
                                                    if (i23 == 2) {
                                                        i12 = ((constraintWidget3 instanceof Barrier) || (constraintWidget4 instanceof Barrier)) ? 4 : 5;
                                                        i13 = 5;
                                                    } else if (i23 == 1) {
                                                        solverVariableCreateObjectVariable3 = solverVariableCreateObjectVariable3;
                                                        solverVariable5 = solverVariable5;
                                                        solverVariableCreateObjectVariable5 = solverVariableCreateObjectVariable5;
                                                        i29 = 6;
                                                        i12 = 4;
                                                        i13 = 8;
                                                    } else if (i23 == 3) {
                                                        if (this.j == -1) {
                                                            if (z9) {
                                                                linearSystem = linearSystem;
                                                                solverVariableCreateObjectVariable3 = solverVariableCreateObjectVariable3;
                                                                solverVariable5 = solverVariable5;
                                                                solverVariableCreateObjectVariable5 = solverVariableCreateObjectVariable5;
                                                                i29 = z2 ? 5 : 4;
                                                            } else {
                                                                linearSystem = linearSystem;
                                                                solverVariableCreateObjectVariable3 = solverVariableCreateObjectVariable3;
                                                                solverVariable5 = solverVariable5;
                                                                solverVariableCreateObjectVariable5 = solverVariableCreateObjectVariable5;
                                                                i29 = 8;
                                                            }
                                                            i12 = 5;
                                                            i13 = 8;
                                                        } else {
                                                            if (z6) {
                                                                if (i6 == 2 || i6 == 1) {
                                                                    i18 = 5;
                                                                    i19 = 4;
                                                                } else {
                                                                    i18 = 8;
                                                                    i19 = 5;
                                                                }
                                                                i13 = i18;
                                                                i12 = i19;
                                                            } else {
                                                                if (i11 > 0) {
                                                                    i12 = 5;
                                                                } else if (i11 != 0 || i10 != 0) {
                                                                    i12 = 4;
                                                                } else if (z9) {
                                                                    i13 = (constraintWidget3 == parent || constraintWidget4 == parent) ? 5 : 4;
                                                                    i12 = 4;
                                                                } else {
                                                                    i12 = 8;
                                                                }
                                                                i13 = 5;
                                                            }
                                                            z18 = true;
                                                            z19 = true;
                                                            z20 = true;
                                                            linearSystem = linearSystem;
                                                        }
                                                        z18 = true;
                                                        z19 = true;
                                                        z20 = true;
                                                    } else {
                                                        linearSystem = linearSystem;
                                                        solverVariableCreateObjectVariable3 = solverVariableCreateObjectVariable3;
                                                        solverVariable5 = solverVariable5;
                                                        solverVariableCreateObjectVariable5 = solverVariableCreateObjectVariable5;
                                                        i29 = 6;
                                                        i12 = 4;
                                                        i13 = 5;
                                                        z18 = false;
                                                        z19 = false;
                                                        z20 = false;
                                                    }
                                                    z18 = true;
                                                    z19 = true;
                                                    z20 = false;
                                                }
                                            } else {
                                                if (solverVariableCreateObjectVariable5.isFinalValue && solverVariable5.isFinalValue) {
                                                    SolverVariable solverVariable7 = solverVariable5;
                                                    linearSystem.addCentering(solverVariableCreateObjectVariable3, solverVariableCreateObjectVariable5, constraintAnchor.getMargin(), f, solverVariable7, solverVariable3, constraintAnchor2.getMargin(), 8);
                                                    if (z2 && z16) {
                                                        int margin = constraintAnchor2.mTarget != null ? constraintAnchor2.getMargin() : 0;
                                                        if (solverVariable7 != solverVariable2) {
                                                            linearSystem.addGreaterThan(solverVariable2, solverVariable3, margin, 5);
                                                            return;
                                                        }
                                                        return;
                                                    }
                                                    return;
                                                }
                                                linearSystem = linearSystem;
                                                solverVariableCreateObjectVariable3 = solverVariableCreateObjectVariable3;
                                                solverVariable5 = solverVariable5;
                                                solverVariableCreateObjectVariable5 = solverVariableCreateObjectVariable5;
                                                i29 = 6;
                                                i12 = 4;
                                                i13 = 5;
                                                z18 = true;
                                                z19 = true;
                                                z20 = false;
                                            }
                                            if (z19 && solverVariableCreateObjectVariable5 == solverVariable5 && constraintWidget3 != parent) {
                                                z19 = false;
                                                z21 = false;
                                            } else {
                                                z21 = true;
                                            }
                                            if (z18) {
                                                if (z15 || z7 || z9 || solverVariableCreateObjectVariable5 != solverVariable || solverVariable5 != solverVariable2) {
                                                    i17 = i29;
                                                    z24 = z2;
                                                } else {
                                                    i17 = 8;
                                                    z24 = false;
                                                    i13 = 8;
                                                    z21 = false;
                                                }
                                                solverVariable4 = solverVariable;
                                                boolean z28 = z24;
                                                constraintWidget = constraintWidget4;
                                                SolverVariable solverVariable8 = solverVariable3;
                                                linearSystem.addCentering(solverVariableCreateObjectVariable3, solverVariableCreateObjectVariable5, constraintAnchor.getMargin(), f, solverVariable5, solverVariable8, constraintAnchor2.getMargin(), i17);
                                                solverVariable5 = solverVariable5;
                                                solverVariable3 = solverVariable8;
                                                z22 = z28;
                                            } else {
                                                solverVariable5 = solverVariable5;
                                                solverVariable4 = solverVariable;
                                                constraintWidget = constraintWidget4;
                                                z22 = z2;
                                            }
                                            if (this.B == 8 && !constraintAnchor2.hasDependents()) {
                                                return;
                                            }
                                            if (z19) {
                                                int i30 = (!z22 || solverVariableCreateObjectVariable5 == solverVariable5 || z15 || !((constraintWidget3 instanceof Barrier) || (constraintWidget instanceof Barrier))) ? i13 : 6;
                                                linearSystem.addGreaterThan(solverVariableCreateObjectVariable3, solverVariableCreateObjectVariable5, constraintAnchor.getMargin(), i30);
                                                linearSystem.addLowerThan(solverVariable3, solverVariable5, -constraintAnchor2.getMargin(), i30);
                                                i13 = i30;
                                            }
                                            if (!z22 || !z10 || (constraintWidget3 instanceof Barrier) || (constraintWidget instanceof Barrier) || constraintWidget == parent) {
                                                iMin2 = i12;
                                                i14 = i13;
                                                z23 = z21;
                                            } else {
                                                iMin2 = 6;
                                                i14 = 6;
                                                z23 = true;
                                            }
                                            if (z23) {
                                                if (z20 && (!z9 || z3)) {
                                                    if (constraintWidget3 != parent && constraintWidget != parent) {
                                                        i29 = iMin2;
                                                    }
                                                    if ((constraintWidget3 instanceof Guideline) || (constraintWidget instanceof Guideline)) {
                                                        i29 = 5;
                                                    }
                                                    if ((constraintWidget3 instanceof Barrier) || (constraintWidget instanceof Barrier)) {
                                                        i29 = 5;
                                                    }
                                                    iMin2 = Math.max(z9 ? 5 : i29, iMin2);
                                                }
                                                if (z22) {
                                                    iMin2 = Math.min(i14, iMin2);
                                                    if (z6 && !z9 && (constraintWidget3 == parent || constraintWidget == parent)) {
                                                        i16 = 4;
                                                    } else {
                                                        i16 = iMin2;
                                                    }
                                                } else {
                                                    i16 = iMin2;
                                                }
                                                linearSystem.addEquality(solverVariableCreateObjectVariable3, solverVariableCreateObjectVariable5, constraintAnchor.getMargin(), i16);
                                                linearSystem.addEquality(solverVariable3, solverVariable5, -constraintAnchor2.getMargin(), i16);
                                            }
                                            if (z22) {
                                                int margin2 = solverVariable4 == solverVariableCreateObjectVariable5 ? constraintAnchor.getMargin() : 0;
                                                if (solverVariableCreateObjectVariable5 != solverVariable4) {
                                                    linearSystem.addGreaterThan(solverVariableCreateObjectVariable3, solverVariable4, margin2, 5);
                                                }
                                            }
                                            if (!z22 || !z15 || i3 != 0 || i10 != 0) {
                                                i15 = 5;
                                            } else if (z15 && i23 == 3) {
                                                linearSystem.addGreaterThan(solverVariable3, solverVariableCreateObjectVariable3, 0, 8);
                                                i15 = 5;
                                            } else {
                                                i15 = 5;
                                                linearSystem.addGreaterThan(solverVariable3, solverVariableCreateObjectVariable3, 0, 5);
                                            }
                                        }
                                        i21 = i15;
                                    } else {
                                        linearSystem.addEquality(solverVariable3, solverVariable5, -constraintAnchor2.getMargin(), 8);
                                        if (z2) {
                                            linearSystem.addGreaterThan(solverVariableCreateObjectVariable3, solverVariable, 0, 5);
                                            i15 = 5;
                                        }
                                        z22 = z2;
                                        i21 = i15;
                                    }
                                    i15 = 5;
                                    z22 = z2;
                                    i21 = i15;
                                } else {
                                    z22 = z2;
                                    solverVariable5 = solverVariable5;
                                    i21 = (z2 && (constraintAnchor.mTarget.mOwner instanceof Barrier)) ? 8 : 5;
                                }
                                if (z22 && z16) {
                                    int margin3 = constraintAnchor2.mTarget != null ? constraintAnchor2.getMargin() : 0;
                                    if (solverVariable5 != solverVariable2) {
                                        linearSystem.addGreaterThan(solverVariable2, solverVariable3, margin3, i21);
                                    }
                                }
                            }

                            public final boolean c(int i) {
                                ConstraintAnchor constraintAnchor;
                                ConstraintAnchor constraintAnchor2;
                                int i2 = i * 2;
                                ConstraintAnchor[] constraintAnchorArr = this.mListAnchors;
                                ConstraintAnchor constraintAnchor3 = constraintAnchorArr[i2];
                                ConstraintAnchor constraintAnchor4 = constraintAnchor3.mTarget;
                                return (constraintAnchor4 == null || constraintAnchor4.mTarget == constraintAnchor3 || (constraintAnchor2 = (constraintAnchor = constraintAnchorArr[i2 + 1]).mTarget) == null || constraintAnchor2.mTarget != constraintAnchor) ? false : true;
                            }

                            public void connect(ConstraintAnchor.Type type, ConstraintWidget constraintWidget, ConstraintAnchor.Type type2, int i) {
                                ConstraintAnchor.Type type3;
                                ConstraintAnchor.Type type4;
                                boolean z;
                                ConstraintAnchor.Type type5 = ConstraintAnchor.Type.CENTER;
                                if (type == type5) {
                                    if (type2 != type5) {
                                        ConstraintAnchor.Type type6 = ConstraintAnchor.Type.LEFT;
                                        if (type2 == type6 || type2 == ConstraintAnchor.Type.RIGHT) {
                                            connect(type6, constraintWidget, type2, 0);
                                            connect(ConstraintAnchor.Type.RIGHT, constraintWidget, type2, 0);
                                            getAnchor(type5).connect(constraintWidget.getAnchor(type2), 0);
                                            return;
                                        }
                                        ConstraintAnchor.Type type7 = ConstraintAnchor.Type.TOP;
                                        if (type2 == type7 || type2 == ConstraintAnchor.Type.BOTTOM) {
                                            connect(type7, constraintWidget, type2, 0);
                                            connect(ConstraintAnchor.Type.BOTTOM, constraintWidget, type2, 0);
                                            getAnchor(type5).connect(constraintWidget.getAnchor(type2), 0);
                                            return;
                                        }
                                        return;
                                    }
                                    ConstraintAnchor.Type type8 = ConstraintAnchor.Type.LEFT;
                                    ConstraintAnchor anchor = getAnchor(type8);
                                    ConstraintAnchor.Type type9 = ConstraintAnchor.Type.RIGHT;
                                    ConstraintAnchor anchor2 = getAnchor(type9);
                                    ConstraintAnchor.Type type10 = ConstraintAnchor.Type.TOP;
                                    ConstraintAnchor anchor3 = getAnchor(type10);
                                    ConstraintAnchor.Type type11 = ConstraintAnchor.Type.BOTTOM;
                                    ConstraintAnchor anchor4 = getAnchor(type11);
                                    boolean z2 = true;
                                    if ((anchor == null || !anchor.isConnected()) && (anchor2 == null || !anchor2.isConnected())) {
                                        connect(type8, constraintWidget, type8, 0);
                                        connect(type9, constraintWidget, type9, 0);
                                        z = true;
                                    } else {
                                        z = false;
                                    }
                                    if ((anchor3 == null || !anchor3.isConnected()) && (anchor4 == null || !anchor4.isConnected())) {
                                        connect(type10, constraintWidget, type10, 0);
                                        connect(type11, constraintWidget, type11, 0);
                                    } else {
                                        z2 = false;
                                    }
                                    if (z && z2) {
                                        getAnchor(type5).connect(constraintWidget.getAnchor(type5), 0);
                                        return;
                                    }
                                    if (z) {
                                        ConstraintAnchor.Type type12 = ConstraintAnchor.Type.CENTER_X;
                                        getAnchor(type12).connect(constraintWidget.getAnchor(type12), 0);
                                        return;
                                    } else {
                                        if (z2) {
                                            ConstraintAnchor.Type type13 = ConstraintAnchor.Type.CENTER_Y;
                                            getAnchor(type13).connect(constraintWidget.getAnchor(type13), 0);
                                            return;
                                        }
                                        return;
                                    }
                                }
                                ConstraintAnchor.Type type14 = ConstraintAnchor.Type.CENTER_X;
                                if (type == type14 && (type2 == (type4 = ConstraintAnchor.Type.LEFT) || type2 == ConstraintAnchor.Type.RIGHT)) {
                                    ConstraintAnchor anchor5 = getAnchor(type4);
                                    ConstraintAnchor anchor6 = constraintWidget.getAnchor(type2);
                                    ConstraintAnchor anchor7 = getAnchor(ConstraintAnchor.Type.RIGHT);
                                    anchor5.connect(anchor6, 0);
                                    anchor7.connect(anchor6, 0);
                                    getAnchor(type14).connect(anchor6, 0);
                                    return;
                                }
                                ConstraintAnchor.Type type15 = ConstraintAnchor.Type.CENTER_Y;
                                if (type == type15 && (type2 == (type3 = ConstraintAnchor.Type.TOP) || type2 == ConstraintAnchor.Type.BOTTOM)) {
                                    ConstraintAnchor anchor8 = constraintWidget.getAnchor(type2);
                                    getAnchor(type3).connect(anchor8, 0);
                                    getAnchor(ConstraintAnchor.Type.BOTTOM).connect(anchor8, 0);
                                    getAnchor(type15).connect(anchor8, 0);
                                    return;
                                }
                                if (type == type14 && type2 == type14) {
                                    ConstraintAnchor.Type type16 = ConstraintAnchor.Type.LEFT;
                                    getAnchor(type16).connect(constraintWidget.getAnchor(type16), 0);
                                    ConstraintAnchor.Type type17 = ConstraintAnchor.Type.RIGHT;
                                    getAnchor(type17).connect(constraintWidget.getAnchor(type17), 0);
                                    getAnchor(type14).connect(constraintWidget.getAnchor(type2), 0);
                                    return;
                                }
                                if (type == type15 && type2 == type15) {
                                    ConstraintAnchor.Type type18 = ConstraintAnchor.Type.TOP;
                                    getAnchor(type18).connect(constraintWidget.getAnchor(type18), 0);
                                    ConstraintAnchor.Type type19 = ConstraintAnchor.Type.BOTTOM;
                                    getAnchor(type19).connect(constraintWidget.getAnchor(type19), 0);
                                    getAnchor(type15).connect(constraintWidget.getAnchor(type2), 0);
                                    return;
                                }
                                ConstraintAnchor anchor9 = getAnchor(type);
                                ConstraintAnchor anchor10 = constraintWidget.getAnchor(type2);
                                if (anchor9.isValidConnection(anchor10)) {
                                    ConstraintAnchor.Type type20 = ConstraintAnchor.Type.BASELINE;
                                    if (type == type20) {
                                        ConstraintAnchor anchor11 = getAnchor(ConstraintAnchor.Type.TOP);
                                        ConstraintAnchor anchor12 = getAnchor(ConstraintAnchor.Type.BOTTOM);
                                        if (anchor11 != null) {
                                            anchor11.reset();
                                        }
                                        if (anchor12 != null) {
                                            anchor12.reset();
                                        }
                                    } else if (type == ConstraintAnchor.Type.TOP || type == ConstraintAnchor.Type.BOTTOM) {
                                        ConstraintAnchor anchor13 = getAnchor(type20);
                                        if (anchor13 != null) {
                                            anchor13.reset();
                                        }
                                        ConstraintAnchor anchor14 = getAnchor(type5);
                                        if (anchor14.getTarget() != anchor10) {
                                            anchor14.reset();
                                        }
                                        ConstraintAnchor opposite = getAnchor(type).getOpposite();
                                        ConstraintAnchor anchor15 = getAnchor(type15);
                                        if (anchor15.isConnected()) {
                                            opposite.reset();
                                            anchor15.reset();
                                        }
                                    } else if (type == ConstraintAnchor.Type.LEFT || type == ConstraintAnchor.Type.RIGHT) {
                                        ConstraintAnchor anchor16 = getAnchor(type5);
                                        if (anchor16.getTarget() != anchor10) {
                                            anchor16.reset();
                                        }
                                        ConstraintAnchor opposite2 = getAnchor(type).getOpposite();
                                        ConstraintAnchor anchor17 = getAnchor(type14);
                                        if (anchor17.isConnected()) {
                                            opposite2.reset();
                                            anchor17.reset();
                                        }
                                    }
                                    anchor9.connect(anchor10, i);
                                }
                            }

                            public void connectCircularConstraint(ConstraintWidget constraintWidget, float f, int i) {
                                ConstraintAnchor.Type type = ConstraintAnchor.Type.CENTER;
                                immediateConnect(type, constraintWidget, type, i, 0);
                                this.mCircleConstraintAngle = f;
                            }

                            public void copy(ConstraintWidget constraintWidget, HashMap<ConstraintWidget, ConstraintWidget> map) {
                                this.mHorizontalResolution = constraintWidget.mHorizontalResolution;
                                this.mVerticalResolution = constraintWidget.mVerticalResolution;
                                this.mMatchConstraintDefaultWidth = constraintWidget.mMatchConstraintDefaultWidth;
                                this.mMatchConstraintDefaultHeight = constraintWidget.mMatchConstraintDefaultHeight;
                                int[] iArr = this.mResolvedMatchConstraintDefault;
                                int[] iArr2 = constraintWidget.mResolvedMatchConstraintDefault;
                                iArr[0] = iArr2[0];
                                iArr[1] = iArr2[1];
                                this.mMatchConstraintMinWidth = constraintWidget.mMatchConstraintMinWidth;
                                this.mMatchConstraintMaxWidth = constraintWidget.mMatchConstraintMaxWidth;
                                this.mMatchConstraintMinHeight = constraintWidget.mMatchConstraintMinHeight;
                                this.mMatchConstraintMaxHeight = constraintWidget.mMatchConstraintMaxHeight;
                                this.mMatchConstraintPercentHeight = constraintWidget.mMatchConstraintPercentHeight;
                                this.mIsWidthWrapContent = constraintWidget.mIsWidthWrapContent;
                                this.mIsHeightWrapContent = constraintWidget.mIsHeightWrapContent;
                                this.j = constraintWidget.j;
                                this.k = constraintWidget.k;
                                int[] iArr3 = constraintWidget.l;
                                this.l = Arrays.copyOf(iArr3, iArr3.length);
                                this.mCircleConstraintAngle = constraintWidget.mCircleConstraintAngle;
                                this.m = constraintWidget.m;
                                this.n = constraintWidget.n;
                                this.mLeft.reset();
                                this.mTop.reset();
                                this.mRight.reset();
                                this.mBottom.reset();
                                this.mBaseline.reset();
                                this.r.reset();
                                this.s.reset();
                                this.mCenter.reset();
                                this.mListDimensionBehaviors = (DimensionBehaviour[]) Arrays.copyOf(this.mListDimensionBehaviors, 2);
                                this.mParent = this.mParent == null ? null : map.get(constraintWidget.mParent);
                                this.u = constraintWidget.u;
                                this.v = constraintWidget.v;
                                this.mDimensionRatio = constraintWidget.mDimensionRatio;
                                this.mDimensionRatioSide = constraintWidget.mDimensionRatioSide;
                                this.mX = constraintWidget.mX;
                                this.mY = constraintWidget.mY;
                                this.mOffsetX = constraintWidget.mOffsetX;
                                this.mOffsetY = constraintWidget.mOffsetY;
                                this.w = constraintWidget.w;
                                this.mMinWidth = constraintWidget.mMinWidth;
                                this.mMinHeight = constraintWidget.mMinHeight;
                                this.x = constraintWidget.x;
                                this.y = constraintWidget.y;
                                this.z = constraintWidget.z;
                                this.A = constraintWidget.A;
                                this.B = constraintWidget.B;
                                this.C = constraintWidget.C;
                                this.D = constraintWidget.D;
                                this.E = constraintWidget.E;
                                this.F = constraintWidget.F;
                                this.G = constraintWidget.G;
                                float[] fArr = this.mWeight;
                                float[] fArr2 = constraintWidget.mWeight;
                                fArr[0] = fArr2[0];
                                fArr[1] = fArr2[1];
                                ConstraintWidget[] constraintWidgetArr = this.mListNextMatchConstraintsWidget;
                                ConstraintWidget[] constraintWidgetArr2 = constraintWidget.mListNextMatchConstraintsWidget;
                                constraintWidgetArr[0] = constraintWidgetArr2[0];
                                constraintWidgetArr[1] = constraintWidgetArr2[1];
                                ConstraintWidget[] constraintWidgetArr3 = this.mNextChainWidget;
                                ConstraintWidget[] constraintWidgetArr4 = constraintWidget.mNextChainWidget;
                                constraintWidgetArr3[0] = constraintWidgetArr4[0];
                                constraintWidgetArr3[1] = constraintWidgetArr4[1];
                                ConstraintWidget constraintWidget2 = constraintWidget.H;
                                this.H = constraintWidget2 == null ? null : map.get(constraintWidget2);
                                ConstraintWidget constraintWidget3 = constraintWidget.I;
                                this.I = constraintWidget3 != null ? map.get(constraintWidget3) : null;
                            }

                            public void createObjectVariables(LinearSystem linearSystem) {
                                linearSystem.createObjectVariable(this.mLeft);
                                linearSystem.createObjectVariable(this.mTop);
                                linearSystem.createObjectVariable(this.mRight);
                                linearSystem.createObjectVariable(this.mBottom);
                                if (this.w > 0) {
                                    linearSystem.createObjectVariable(this.mBaseline);
                                }
                            }

                            public void ensureMeasureRequested() {
                                this.a = true;
                            }

                            public void ensureWidgetRuns() {
                                if (this.mHorizontalRun == null) {
                                    this.mHorizontalRun = new HorizontalWidgetRun(this);
                                }
                                if (this.mVerticalRun == null) {
                                    this.mVerticalRun = new VerticalWidgetRun(this);
                                }
                            }

                            public ConstraintAnchor getAnchor(ConstraintAnchor.Type type) {
                                switch (a.a[type.ordinal()]) {
                                    case 1:
                                        return this.mLeft;
                                    case 2:
                                        return this.mTop;
                                    case 3:
                                        return this.mRight;
                                    case 4:
                                        return this.mBottom;
                                    case 5:
                                        return this.mBaseline;
                                    case 6:
                                        return this.mCenter;
                                    case 7:
                                        return this.r;
                                    case 8:
                                        return this.s;
                                    default:
                                        gi0.a(type.name());
                                    case 9:
                                        return null;
                                }
                            }

                            public ArrayList<ConstraintAnchor> getAnchors() {
                                return this.mAnchors;
                            }

                            public int getBaselineDistance() {
                                return this.w;
                            }

                            public float getBiasPercent(int i) {
                                if (i == 0) {
                                    return this.x;
                                }
                                if (i == 1) {
                                    return this.y;
                                }
                                return -1.0f;
                            }

                            public int getBottom() {
                                return getY() + this.v;
                            }

                            public Object getCompanionWidget() {
                                return this.z;
                            }

                            public int getContainerItemSkip() {
                                return this.A;
                            }

                            public String getDebugName() {
                                return this.D;
                            }

                            public DimensionBehaviour getDimensionBehaviour(int i) {
                                if (i == 0) {
                                    return getHorizontalDimensionBehaviour();
                                }
                                if (i == 1) {
                                    return getVerticalDimensionBehaviour();
                                }
                                return null;
                            }

                            public float getDimensionRatio() {
                                return this.mDimensionRatio;
                            }

                            public int getDimensionRatioSide() {
                                return this.mDimensionRatioSide;
                            }

                            public boolean getHasBaseline() {
                                return this.m;
                            }

                            public int getHeight() {
                                if (this.B == 8) {
                                    return 0;
                                }
                                return this.v;
                            }

                            public float getHorizontalBiasPercent() {
                                return this.x;
                            }

                            public ConstraintWidget getHorizontalChainControlWidget() {
                                if (!isInHorizontalChain()) {
                                    return null;
                                }
                                ConstraintWidget constraintWidget = this;
                                ConstraintWidget constraintWidget2 = null;
                                while (constraintWidget2 == null && constraintWidget != null) {
                                    ConstraintAnchor anchor = constraintWidget.getAnchor(ConstraintAnchor.Type.LEFT);
                                    ConstraintAnchor target = anchor == null ? null : anchor.getTarget();
                                    ConstraintWidget owner = target == null ? null : target.getOwner();
                                    if (owner == getParent()) {
                                        return constraintWidget;
                                    }
                                    ConstraintAnchor target2 = owner == null ? null : owner.getAnchor(ConstraintAnchor.Type.RIGHT).getTarget();
                                    if (target2 == null || target2.getOwner() == constraintWidget) {
                                        constraintWidget = owner;
                                    } else {
                                        constraintWidget2 = constraintWidget;
                                    }
                                }
                                return constraintWidget2;
                            }

                            public int getHorizontalChainStyle() {
                                return this.F;
                            }

                            public DimensionBehaviour getHorizontalDimensionBehaviour() {
                                return this.mListDimensionBehaviors[0];
                            }

                            public int getHorizontalMargin() {
                                ConstraintAnchor constraintAnchor = this.mLeft;
                                int i = constraintAnchor != null ? constraintAnchor.mMargin : 0;
                                ConstraintAnchor constraintAnchor2 = this.mRight;
                                return constraintAnchor2 != null ? i + constraintAnchor2.mMargin : i;
                            }

                            public int getLastHorizontalMeasureSpec() {
                                return this.p;
                            }

                            public int getLastVerticalMeasureSpec() {
                                return this.q;
                            }

                            public int getLeft() {
                                return getX();
                            }

                            public int getLength(int i) {
                                if (i == 0) {
                                    return getWidth();
                                }
                                if (i == 1) {
                                    return getHeight();
                                }
                                return 0;
                            }

                            public int getMaxHeight() {
                                return this.l[1];
                            }

                            public int getMaxWidth() {
                                return this.l[0];
                            }

                            public int getMinHeight() {
                                return this.mMinHeight;
                            }

                            public int getMinWidth() {
                                return this.mMinWidth;
                            }

                            public ConstraintWidget getNextChainMember(int i) {
                                ConstraintAnchor constraintAnchor;
                                ConstraintAnchor constraintAnchor2;
                                if (i != 0) {
                                    if (i == 1 && (constraintAnchor2 = (constraintAnchor = this.mBottom).mTarget) != null && constraintAnchor2.mTarget == constraintAnchor) {
                                        return constraintAnchor2.mOwner;
                                    }
                                    return null;
                                }
                                ConstraintAnchor constraintAnchor3 = this.mRight;
                                ConstraintAnchor constraintAnchor4 = constraintAnchor3.mTarget;
                                if (constraintAnchor4 == null || constraintAnchor4.mTarget != constraintAnchor3) {
                                    return null;
                                }
                                return constraintAnchor4.mOwner;
                            }

                            public int getOptimizerWrapHeight() {
                                int i = this.v;
                                if (this.mListDimensionBehaviors[1] != DimensionBehaviour.MATCH_CONSTRAINT) {
                                    return i;
                                }
                                int i2 = this.mMatchConstraintDefaultHeight;
                                int iMax = this.mMatchConstraintMinHeight;
                                if (i2 == 1) {
                                    iMax = Math.max(iMax, i);
                                } else if (iMax > 0) {
                                    this.v = iMax;
                                } else {
                                    iMax = 0;
                                }
                                int i3 = this.mMatchConstraintMaxHeight;
                                return (i3 <= 0 || i3 >= iMax) ? iMax : i3;
                            }

                            public int getOptimizerWrapWidth() {
                                int i = this.u;
                                int iMax = 0;
                                if (this.mListDimensionBehaviors[0] != DimensionBehaviour.MATCH_CONSTRAINT) {
                                    return i;
                                }
                                int i2 = this.mMatchConstraintDefaultWidth;
                                int i3 = this.mMatchConstraintMinWidth;
                                if (i2 == 1) {
                                    iMax = Math.max(i3, i);
                                } else if (i3 > 0) {
                                    this.u = i3;
                                    iMax = i3;
                                }
                                int i4 = this.mMatchConstraintMaxWidth;
                                return (i4 <= 0 || i4 >= iMax) ? iMax : i4;
                            }

                            public ConstraintWidget getParent() {
                                return this.mParent;
                            }

                            public ConstraintWidget getPreviousChainMember(int i) {
                                ConstraintAnchor constraintAnchor;
                                ConstraintAnchor constraintAnchor2;
                                if (i != 0) {
                                    if (i == 1 && (constraintAnchor2 = (constraintAnchor = this.mTop).mTarget) != null && constraintAnchor2.mTarget == constraintAnchor) {
                                        return constraintAnchor2.mOwner;
                                    }
                                    return null;
                                }
                                ConstraintAnchor constraintAnchor3 = this.mLeft;
                                ConstraintAnchor constraintAnchor4 = constraintAnchor3.mTarget;
                                if (constraintAnchor4 == null || constraintAnchor4.mTarget != constraintAnchor3) {
                                    return null;
                                }
                                return constraintAnchor4.mOwner;
                            }

                            public int getRight() {
                                return getX() + this.u;
                            }

                            public int getRootX() {
                                return this.mX + this.mOffsetX;
                            }

                            public int getRootY() {
                                return this.mY + this.mOffsetY;
                            }

                            public WidgetRun getRun(int i) {
                                if (i == 0) {
                                    return this.mHorizontalRun;
                                }
                                if (i == 1) {
                                    return this.mVerticalRun;
                                }
                                return null;
                            }

                            public void getSceneString(StringBuilder sb) {
                                sb.append("  " + this.stringId + ":{\n");
                                StringBuilder sb2 = new StringBuilder("    actualWidth:");
                                sb2.append(this.u);
                                sb.append(sb2.toString());
                                sb.append("\n");
                                sb.append("    actualHeight:" + this.v);
                                sb.append("\n");
                                sb.append("    actualLeft:" + this.mX);
                                sb.append("\n");
                                sb.append("    actualTop:" + this.mY);
                                sb.append("\n");
                                getSceneString(sb, "left", this.mLeft);
                                getSceneString(sb, "top", this.mTop);
                                getSceneString(sb, "right", this.mRight);
                                getSceneString(sb, "bottom", this.mBottom);
                                getSceneString(sb, "baseline", this.mBaseline);
                                getSceneString(sb, "centerX", this.r);
                                getSceneString(sb, "centerY", this.s);
                                getSceneString(sb, "    width", this.u, this.mMinWidth, this.l[0], this.c, this.mMatchConstraintMinWidth, this.mMatchConstraintDefaultWidth, this.mMatchConstraintPercentWidth, this.mListDimensionBehaviors[0], this.mWeight[0]);
                                getSceneString(sb, "    height", this.v, this.mMinHeight, this.l[1], this.d, this.mMatchConstraintMinHeight, this.mMatchConstraintDefaultHeight, this.mMatchConstraintPercentHeight, this.mListDimensionBehaviors[1], this.mWeight[1]);
                                g(sb, "    dimensionRatio", this.mDimensionRatio, this.mDimensionRatioSide);
                                f(sb, "    horizontalBias", this.x, DEFAULT_BIAS);
                                f(sb, "    verticalBias", this.y, DEFAULT_BIAS);
                                e(this.F, 0, "    horizontalChainStyle", sb);
                                e(this.G, 0, "    verticalChainStyle", sb);
                                sb.append("  }");
                            }

                            public int getTop() {
                                return getY();
                            }

                            public String getType() {
                                return this.E;
                            }

                            public float getVerticalBiasPercent() {
                                return this.y;
                            }

                            public ConstraintWidget getVerticalChainControlWidget() {
                                if (!isInVerticalChain()) {
                                    return null;
                                }
                                ConstraintWidget constraintWidget = this;
                                ConstraintWidget constraintWidget2 = null;
                                while (constraintWidget2 == null && constraintWidget != null) {
                                    ConstraintAnchor anchor = constraintWidget.getAnchor(ConstraintAnchor.Type.TOP);
                                    ConstraintAnchor target = anchor == null ? null : anchor.getTarget();
                                    ConstraintWidget owner = target == null ? null : target.getOwner();
                                    if (owner == getParent()) {
                                        return constraintWidget;
                                    }
                                    ConstraintAnchor target2 = owner == null ? null : owner.getAnchor(ConstraintAnchor.Type.BOTTOM).getTarget();
                                    if (target2 == null || target2.getOwner() == constraintWidget) {
                                        constraintWidget = owner;
                                    } else {
                                        constraintWidget2 = constraintWidget;
                                    }
                                }
                                return constraintWidget2;
                            }

                            public int getVerticalChainStyle() {
                                return this.G;
                            }

                            public DimensionBehaviour getVerticalDimensionBehaviour() {
                                return this.mListDimensionBehaviors[1];
                            }

                            public int getVerticalMargin() {
                                int i = this.mLeft != null ? this.mTop.mMargin : 0;
                                return this.mRight != null ? i + this.mBottom.mMargin : i;
                            }

                            public int getVisibility() {
                                return this.B;
                            }

                            public int getWidth() {
                                if (this.B == 8) {
                                    return 0;
                                }
                                return this.u;
                            }

                            public int getWrapBehaviorInParent() {
                                return this.i;
                            }

                            public int getX() {
                                ConstraintWidget constraintWidget = this.mParent;
                                return (constraintWidget == null || !(constraintWidget instanceof ConstraintWidgetContainer)) ? this.mX : ((ConstraintWidgetContainer) constraintWidget).M + this.mX;
                            }

                            public int getY() {
                                ConstraintWidget constraintWidget = this.mParent;
                                return (constraintWidget == null || !(constraintWidget instanceof ConstraintWidgetContainer)) ? this.mY : ((ConstraintWidgetContainer) constraintWidget).N + this.mY;
                            }

                            public boolean hasBaseline() {
                                return this.m;
                            }

                            public boolean hasDanglingDimension(int i) {
                                if (i == 0) {
                                    return (this.mLeft.mTarget != null ? 1 : 0) + (this.mRight.mTarget != null ? 1 : 0) < 2;
                                }
                                return ((this.mTop.mTarget != null ? 1 : 0) + (this.mBottom.mTarget != null ? 1 : 0)) + (this.mBaseline.mTarget != null ? 1 : 0) < 2;
                            }

                            public boolean hasDependencies() {
                                int size = this.mAnchors.size();
                                for (int i = 0; i < size; i++) {
                                    if (this.mAnchors.get(i).hasDependents()) {
                                        return true;
                                    }
                                }
                                return false;
                            }

                            public boolean hasDimensionOverride() {
                                return (this.c == -1 && this.d == -1) ? false : true;
                            }

                            public boolean hasResolvedTargets(int i, int i2) {
                                ConstraintAnchor constraintAnchor;
                                ConstraintAnchor constraintAnchor2;
                                if (i == 0) {
                                    ConstraintAnchor constraintAnchor3 = this.mLeft.mTarget;
                                    if (constraintAnchor3 != null && constraintAnchor3.hasFinalValue() && (constraintAnchor2 = this.mRight.mTarget) != null && constraintAnchor2.hasFinalValue()) {
                                        return (this.mRight.mTarget.getFinalValue() - this.mRight.getMargin()) - (this.mLeft.getMargin() + this.mLeft.mTarget.getFinalValue()) >= i2;
                                    }
                                } else {
                                    ConstraintAnchor constraintAnchor4 = this.mTop.mTarget;
                                    if (constraintAnchor4 != null && constraintAnchor4.hasFinalValue() && (constraintAnchor = this.mBottom.mTarget) != null && constraintAnchor.hasFinalValue()) {
                                        if ((this.mBottom.mTarget.getFinalValue() - this.mBottom.getMargin()) - (this.mTop.getMargin() + this.mTop.mTarget.getFinalValue()) >= i2) {
                                            return true;
                                        }
                                    }
                                }
                                return false;
                            }

                            public void immediateConnect(ConstraintAnchor.Type type, ConstraintWidget constraintWidget, ConstraintAnchor.Type type2, int i, int i2) {
                                getAnchor(type).connect(constraintWidget.getAnchor(type2), i, i2, true);
                            }

                            public boolean isAnimated() {
                                return this.C;
                            }

                            public boolean isHeightWrapContent() {
                                return this.mIsHeightWrapContent;
                            }

                            public boolean isHorizontalSolvingPassDone() {
                                return this.g;
                            }

                            public boolean isInBarrier(int i) {
                                return this.t[i];
                            }

                            public boolean isInHorizontalChain() {
                                ConstraintAnchor constraintAnchor = this.mLeft;
                                ConstraintAnchor constraintAnchor2 = constraintAnchor.mTarget;
                                if (constraintAnchor2 != null && constraintAnchor2.mTarget == constraintAnchor) {
                                    return true;
                                }
                                ConstraintAnchor constraintAnchor3 = this.mRight;
                                ConstraintAnchor constraintAnchor4 = constraintAnchor3.mTarget;
                                return constraintAnchor4 != null && constraintAnchor4.mTarget == constraintAnchor3;
                            }

                            public boolean isInPlaceholder() {
                                return this.n;
                            }

                            public boolean isInVerticalChain() {
                                ConstraintAnchor constraintAnchor = this.mTop;
                                ConstraintAnchor constraintAnchor2 = constraintAnchor.mTarget;
                                if (constraintAnchor2 != null && constraintAnchor2.mTarget == constraintAnchor) {
                                    return true;
                                }
                                ConstraintAnchor constraintAnchor3 = this.mBottom;
                                ConstraintAnchor constraintAnchor4 = constraintAnchor3.mTarget;
                                return constraintAnchor4 != null && constraintAnchor4.mTarget == constraintAnchor3;
                            }

                            public boolean isInVirtualLayout() {
                                return this.o;
                            }

                            public boolean isMeasureRequested() {
                                return this.a && this.B != 8;
                            }

                            public boolean isResolvedHorizontally() {
                                if (this.e) {
                                    return true;
                                }
                                return this.mLeft.hasFinalValue() && this.mRight.hasFinalValue();
                            }

                            public boolean isResolvedVertically() {
                                if (this.f) {
                                    return true;
                                }
                                return this.mTop.hasFinalValue() && this.mBottom.hasFinalValue();
                            }

                            public boolean isRoot() {
                                return this.mParent == null;
                            }

                            public boolean isSpreadHeight() {
                                return this.mMatchConstraintDefaultHeight == 0 && this.mDimensionRatio == qf.HUE_RED && this.mMatchConstraintMinHeight == 0 && this.mMatchConstraintMaxHeight == 0 && this.mListDimensionBehaviors[1] == DimensionBehaviour.MATCH_CONSTRAINT;
                            }

                            public boolean isSpreadWidth() {
                                return this.mMatchConstraintDefaultWidth == 0 && this.mDimensionRatio == qf.HUE_RED && this.mMatchConstraintMinWidth == 0 && this.mMatchConstraintMaxWidth == 0 && this.mListDimensionBehaviors[0] == DimensionBehaviour.MATCH_CONSTRAINT;
                            }

                            public boolean isVerticalSolvingPassDone() {
                                return this.h;
                            }

                            public boolean isWidthWrapContent() {
                                return this.mIsWidthWrapContent;
                            }

                            public void markHorizontalSolvingPassDone() {
                                this.g = true;
                            }

                            public void markVerticalSolvingPassDone() {
                                this.h = true;
                            }

                            public boolean oppositeDimensionDependsOn(int i) {
                                char c = i == 0 ? (char) 1 : (char) 0;
                                DimensionBehaviour[] dimensionBehaviourArr = this.mListDimensionBehaviors;
                                DimensionBehaviour dimensionBehaviour = dimensionBehaviourArr[i];
                                DimensionBehaviour dimensionBehaviour2 = dimensionBehaviourArr[c];
                                DimensionBehaviour dimensionBehaviour3 = DimensionBehaviour.MATCH_CONSTRAINT;
                                return dimensionBehaviour == dimensionBehaviour3 && dimensionBehaviour2 == dimensionBehaviour3;
                            }

                            public boolean oppositeDimensionsTied() {
                                DimensionBehaviour[] dimensionBehaviourArr = this.mListDimensionBehaviors;
                                DimensionBehaviour dimensionBehaviour = dimensionBehaviourArr[0];
                                DimensionBehaviour dimensionBehaviour2 = DimensionBehaviour.MATCH_CONSTRAINT;
                                return dimensionBehaviour == dimensionBehaviour2 && dimensionBehaviourArr[1] == dimensionBehaviour2;
                            }

                            public void reset() {
                                this.mLeft.reset();
                                this.mTop.reset();
                                this.mRight.reset();
                                this.mBottom.reset();
                                this.mBaseline.reset();
                                this.r.reset();
                                this.s.reset();
                                this.mCenter.reset();
                                this.mParent = null;
                                this.mCircleConstraintAngle = Float.NaN;
                                this.u = 0;
                                this.v = 0;
                                this.mDimensionRatio = qf.HUE_RED;
                                this.mDimensionRatioSide = -1;
                                this.mX = 0;
                                this.mY = 0;
                                this.mOffsetX = 0;
                                this.mOffsetY = 0;
                                this.w = 0;
                                this.mMinWidth = 0;
                                this.mMinHeight = 0;
                                float f = DEFAULT_BIAS;
                                this.x = f;
                                this.y = f;
                                DimensionBehaviour[] dimensionBehaviourArr = this.mListDimensionBehaviors;
                                DimensionBehaviour dimensionBehaviour = DimensionBehaviour.FIXED;
                                dimensionBehaviourArr[0] = dimensionBehaviour;
                                dimensionBehaviourArr[1] = dimensionBehaviour;
                                this.z = null;
                                this.A = 0;
                                this.B = 0;
                                this.E = null;
                                this.F = 0;
                                this.G = 0;
                                float[] fArr = this.mWeight;
                                fArr[0] = -1.0f;
                                fArr[1] = -1.0f;
                                this.mHorizontalResolution = -1;
                                this.mVerticalResolution = -1;
                                int[] iArr = this.l;
                                iArr[0] = Integer.MAX_VALUE;
                                iArr[1] = Integer.MAX_VALUE;
                                this.mMatchConstraintDefaultWidth = 0;
                                this.mMatchConstraintDefaultHeight = 0;
                                this.mMatchConstraintPercentWidth = 1.0f;
                                this.mMatchConstraintPercentHeight = 1.0f;
                                this.mMatchConstraintMaxWidth = Integer.MAX_VALUE;
                                this.mMatchConstraintMaxHeight = Integer.MAX_VALUE;
                                this.mMatchConstraintMinWidth = 0;
                                this.mMatchConstraintMinHeight = 0;
                                this.j = -1;
                                this.k = 1.0f;
                                boolean[] zArr = this.isTerminalWidget;
                                zArr[0] = true;
                                zArr[1] = true;
                                this.o = false;
                                boolean[] zArr2 = this.t;
                                zArr2[0] = false;
                                zArr2[1] = false;
                                this.a = true;
                                int[] iArr2 = this.mResolvedMatchConstraintDefault;
                                iArr2[0] = 0;
                                iArr2[1] = 0;
                                this.c = -1;
                                this.d = -1;
                            }

                            public void resetAllConstraints() {
                                resetAnchors();
                                setVerticalBiasPercent(DEFAULT_BIAS);
                                setHorizontalBiasPercent(DEFAULT_BIAS);
                            }

                            public void resetAnchor(ConstraintAnchor constraintAnchor) {
                                if (getParent() != null && (getParent() instanceof ConstraintWidgetContainer) && ((ConstraintWidgetContainer) getParent()).handlesInternalConstraints()) {
                                    return;
                                }
                                ConstraintAnchor anchor = getAnchor(ConstraintAnchor.Type.LEFT);
                                ConstraintAnchor anchor2 = getAnchor(ConstraintAnchor.Type.RIGHT);
                                ConstraintAnchor anchor3 = getAnchor(ConstraintAnchor.Type.TOP);
                                ConstraintAnchor anchor4 = getAnchor(ConstraintAnchor.Type.BOTTOM);
                                ConstraintAnchor anchor5 = getAnchor(ConstraintAnchor.Type.CENTER);
                                ConstraintAnchor anchor6 = getAnchor(ConstraintAnchor.Type.CENTER_X);
                                ConstraintAnchor anchor7 = getAnchor(ConstraintAnchor.Type.CENTER_Y);
                                if (constraintAnchor == anchor5) {
                                    if (anchor.isConnected() && anchor2.isConnected() && anchor.getTarget() == anchor2.getTarget()) {
                                        anchor.reset();
                                        anchor2.reset();
                                    }
                                    if (anchor3.isConnected() && anchor4.isConnected() && anchor3.getTarget() == anchor4.getTarget()) {
                                        anchor3.reset();
                                        anchor4.reset();
                                    }
                                    this.x = 0.5f;
                                    this.y = 0.5f;
                                } else if (constraintAnchor == anchor6) {
                                    if (anchor.isConnected() && anchor2.isConnected() && anchor.getTarget().getOwner() == anchor2.getTarget().getOwner()) {
                                        anchor.reset();
                                        anchor2.reset();
                                    }
                                    this.x = 0.5f;
                                } else if (constraintAnchor == anchor7) {
                                    if (anchor3.isConnected() && anchor4.isConnected() && anchor3.getTarget().getOwner() == anchor4.getTarget().getOwner()) {
                                        anchor3.reset();
                                        anchor4.reset();
                                    }
                                    this.y = 0.5f;
                                } else if (constraintAnchor == anchor || constraintAnchor == anchor2) {
                                    if (anchor.isConnected() && anchor.getTarget() == anchor2.getTarget()) {
                                        anchor5.reset();
                                    }
                                } else if ((constraintAnchor == anchor3 || constraintAnchor == anchor4) && anchor3.isConnected() && anchor3.getTarget() == anchor4.getTarget()) {
                                    anchor5.reset();
                                }
                                constraintAnchor.reset();
                            }

                            public void resetAnchors() {
                                ConstraintWidget parent = getParent();
                                if (parent != null && (parent instanceof ConstraintWidgetContainer) && ((ConstraintWidgetContainer) getParent()).handlesInternalConstraints()) {
                                    return;
                                }
                                int size = this.mAnchors.size();
                                for (int i = 0; i < size; i++) {
                                    this.mAnchors.get(i).reset();
                                }
                            }

                            public void resetFinalResolution() {
                                this.e = false;
                                this.f = false;
                                this.g = false;
                                this.h = false;
                                int size = this.mAnchors.size();
                                for (int i = 0; i < size; i++) {
                                    this.mAnchors.get(i).resetFinalResolution();
                                }
                            }

                            public void resetSolverVariables(Cache cache) {
                                this.mLeft.resetSolverVariable(cache);
                                this.mTop.resetSolverVariable(cache);
                                this.mRight.resetSolverVariable(cache);
                                this.mBottom.resetSolverVariable(cache);
                                this.mBaseline.resetSolverVariable(cache);
                                this.mCenter.resetSolverVariable(cache);
                                this.r.resetSolverVariable(cache);
                                this.s.resetSolverVariable(cache);
                            }

                            public void resetSolvingPassFlag() {
                                this.g = false;
                                this.h = false;
                            }

                            public StringBuilder serialize(StringBuilder sb) {
                                sb.append("{\n");
                                d(sb, "left", this.mLeft);
                                d(sb, "top", this.mTop);
                                d(sb, "right", this.mRight);
                                d(sb, "bottom", this.mBottom);
                                d(sb, "baseline", this.mBaseline);
                                d(sb, "centerX", this.r);
                                d(sb, "centerY", this.s);
                                ConstraintAnchor constraintAnchor = this.mCenter;
                                float f = this.mCircleConstraintAngle;
                                if (constraintAnchor.mTarget != null && !Float.isNaN(f)) {
                                    sb.append("circle : [ '");
                                    sb.append(constraintAnchor.mTarget);
                                    sb.append("',");
                                    sb.append(constraintAnchor.mMargin);
                                    sb.append(",");
                                    sb.append(f);
                                    sb.append(",");
                                    sb.append(" ] ,\n");
                                }
                                h(sb, "width", this.u, this.mMinWidth, this.l[0], this.c, this.mMatchConstraintMinWidth, this.mMatchConstraintDefaultWidth, this.mMatchConstraintPercentWidth, this.mWeight[0]);
                                h(sb, "height", this.v, this.mMinHeight, this.l[1], this.d, this.mMatchConstraintMinHeight, this.mMatchConstraintDefaultHeight, this.mMatchConstraintPercentHeight, this.mWeight[1]);
                                g(sb, "dimensionRatio", this.mDimensionRatio, this.mDimensionRatioSide);
                                f(sb, "horizontalBias", this.x, DEFAULT_BIAS);
                                f(sb, "verticalBias", this.y, DEFAULT_BIAS);
                                sb.append("}\n");
                                return sb;
                            }

                            public void setAnimated(boolean z) {
                                this.C = z;
                            }

                            public void setBaselineDistance(int i) {
                                this.w = i;
                                this.m = i > 0;
                            }

                            public void setCompanionWidget(Object obj) {
                                this.z = obj;
                            }

                            public void setContainerItemSkip(int i) {
                                if (i >= 0) {
                                    this.A = i;
                                } else {
                                    this.A = 0;
                                }
                            }

                            public void setDebugName(String str) {
                                this.D = str;
                            }

                            public void setDebugSolverName(LinearSystem linearSystem, String str) {
                                this.D = str;
                                SolverVariable solverVariableCreateObjectVariable = linearSystem.createObjectVariable(this.mLeft);
                                SolverVariable solverVariableCreateObjectVariable2 = linearSystem.createObjectVariable(this.mTop);
                                SolverVariable solverVariableCreateObjectVariable3 = linearSystem.createObjectVariable(this.mRight);
                                SolverVariable solverVariableCreateObjectVariable4 = linearSystem.createObjectVariable(this.mBottom);
                                solverVariableCreateObjectVariable.setName(str + ".left");
                                solverVariableCreateObjectVariable2.setName(str + ".top");
                                solverVariableCreateObjectVariable3.setName(str + ".right");
                                solverVariableCreateObjectVariable4.setName(str + ".bottom");
                                linearSystem.createObjectVariable(this.mBaseline).setName(str + ".baseline");
                            }

                            public void setDimension(int i, int i2) {
                                this.u = i;
                                int i3 = this.mMinWidth;
                                if (i < i3) {
                                    this.u = i3;
                                }
                                this.v = i2;
                                int i4 = this.mMinHeight;
                                if (i2 < i4) {
                                    this.v = i4;
                                }
                            }

                            /* JADX WARN: Code duplicated, block: B:39:0x0086 A[PHI: r0
  0x0086: PHI (r0v2 int) = (r0v1 int), (r0v0 int), (r0v0 int), (r0v0 int), (r0v0 int), (r0v0 int) binds: [B:46:0x0086, B:36:0x007f, B:24:0x0051, B:26:0x0057, B:28:0x0063, B:30:0x0067] A[DONT_GENERATE, DONT_INLINE]] */
                            /* JADX WARN: Unsupported multi-entry loop pattern (BACK_EDGE: B:39:0x0086 -> B:40:0x0087). Please report as a decompilation issue!!! */
                            public void setDimensionRatio(String str) {
                                float fAbs;
                                int i = 0;
                                if (str == null || str.length() == 0) {
                                    this.mDimensionRatio = qf.HUE_RED;
                                    return;
                                }
                                int length = str.length();
                                int iIndexOf = str.indexOf(44);
                                int i2 = 0;
                                int i3 = -1;
                                if (iIndexOf > 0 && iIndexOf < length - 1) {
                                    String strSubstring = str.substring(0, iIndexOf);
                                    if (!strSubstring.equalsIgnoreCase(ExifInterface.LONGITUDE_WEST)) {
                                        i2 = strSubstring.equalsIgnoreCase("H") ? 1 : -1;
                                    }
                                    i3 = i2;
                                    i2 = iIndexOf + 1;
                                }
                                int iIndexOf2 = str.indexOf(58);
                                try {
                                    if (iIndexOf2 < 0 || iIndexOf2 >= length - 1) {
                                        String strSubstring2 = str.substring(i2);
                                        if (strSubstring2.length() > 0) {
                                            fAbs = Float.parseFloat(strSubstring2);
                                        } else {
                                            fAbs = i;
                                        }
                                    } else {
                                        String strSubstring3 = str.substring(i2, iIndexOf2);
                                        String strSubstring4 = str.substring(iIndexOf2 + 1);
                                        if (strSubstring3.length() <= 0 || strSubstring4.length() <= 0) {
                                            fAbs = i;
                                        } else {
                                            float f = Float.parseFloat(strSubstring3);
                                            float f2 = Float.parseFloat(strSubstring4);
                                            if (f <= qf.HUE_RED || f2 <= qf.HUE_RED) {
                                                fAbs = i;
                                            } else {
                                                fAbs = i3 == 1 ? Math.abs(f2 / f) : Math.abs(f / f2);
                                            }
                                        }
                                    }
                                } catch (NumberFormatException unused) {
                                }
                                i = (fAbs > i ? 1 : (fAbs == i ? 0 : -1));
                                if (i > 0) {
                                    this.mDimensionRatio = fAbs;
                                    this.mDimensionRatioSide = i3;
                                }
                            }

                            public void setFinalBaseline(int i) {
                                if (this.m) {
                                    int i2 = i - this.w;
                                    int i3 = this.v + i2;
                                    this.mY = i2;
                                    this.mTop.setFinalValue(i2);
                                    this.mBottom.setFinalValue(i3);
                                    this.mBaseline.setFinalValue(i);
                                    this.f = true;
                                }
                            }

                            public void setFinalFrame(int i, int i2, int i3, int i4, int i5, int i6) {
                                setFrame(i, i2, i3, i4);
                                setBaselineDistance(i5);
                                if (i6 == 0) {
                                    this.e = true;
                                    this.f = false;
                                } else if (i6 == 1) {
                                    this.e = false;
                                    this.f = true;
                                } else if (i6 == 2) {
                                    this.e = true;
                                    this.f = true;
                                } else {
                                    this.e = false;
                                    this.f = false;
                                }
                            }

                            public void setFinalHorizontal(int i, int i2) {
                                if (this.e) {
                                    return;
                                }
                                this.mLeft.setFinalValue(i);
                                this.mRight.setFinalValue(i2);
                                this.mX = i;
                                this.u = i2 - i;
                                this.e = true;
                            }

                            public void setFinalLeft(int i) {
                                this.mLeft.setFinalValue(i);
                                this.mX = i;
                            }

                            public void setFinalTop(int i) {
                                this.mTop.setFinalValue(i);
                                this.mY = i;
                            }

                            public void setFinalVertical(int i, int i2) {
                                if (this.f) {
                                    return;
                                }
                                this.mTop.setFinalValue(i);
                                this.mBottom.setFinalValue(i2);
                                this.mY = i;
                                this.v = i2 - i;
                                if (this.m) {
                                    this.mBaseline.setFinalValue(i + this.w);
                                }
                                this.f = true;
                            }

                            public void setFrame(int i, int i2, int i3, int i4) {
                                int i5;
                                int i6;
                                int i7 = i3 - i;
                                int i8 = i4 - i2;
                                this.mX = i;
                                this.mY = i2;
                                if (this.B == 8) {
                                    this.u = 0;
                                    this.v = 0;
                                    return;
                                }
                                DimensionBehaviour[] dimensionBehaviourArr = this.mListDimensionBehaviors;
                                DimensionBehaviour dimensionBehaviour = dimensionBehaviourArr[0];
                                DimensionBehaviour dimensionBehaviour2 = DimensionBehaviour.FIXED;
                                if (dimensionBehaviour == dimensionBehaviour2 && i7 < (i6 = this.u)) {
                                    i7 = i6;
                                }
                                if (dimensionBehaviourArr[1] == dimensionBehaviour2 && i8 < (i5 = this.v)) {
                                    i8 = i5;
                                }
                                this.u = i7;
                                this.v = i8;
                                int i9 = this.mMinHeight;
                                if (i8 < i9) {
                                    this.v = i9;
                                }
                                int i10 = this.mMinWidth;
                                if (i7 < i10) {
                                    this.u = i10;
                                } else {
                                    i10 = i7;
                                }
                                int i11 = this.mMatchConstraintMaxWidth;
                                if (i11 > 0 && dimensionBehaviour == DimensionBehaviour.MATCH_CONSTRAINT) {
                                    this.u = Math.min(i10, i11);
                                }
                                int i12 = this.mMatchConstraintMaxHeight;
                                if (i12 > 0 && this.mListDimensionBehaviors[1] == DimensionBehaviour.MATCH_CONSTRAINT) {
                                    this.v = Math.min(this.v, i12);
                                }
                                int i13 = this.u;
                                if (i7 != i13) {
                                    this.c = i13;
                                }
                                int i14 = this.v;
                                if (i8 != i14) {
                                    this.d = i14;
                                }
                            }

                            public void setGoneMargin(ConstraintAnchor.Type type, int i) {
                                int i2 = a.a[type.ordinal()];
                                if (i2 == 1) {
                                    this.mLeft.d = i;
                                    return;
                                }
                                if (i2 == 2) {
                                    this.mTop.d = i;
                                    return;
                                }
                                if (i2 == 3) {
                                    this.mRight.d = i;
                                } else if (i2 == 4) {
                                    this.mBottom.d = i;
                                } else {
                                    if (i2 != 5) {
                                        return;
                                    }
                                    this.mBaseline.d = i;
                                }
                            }

                            public void setHasBaseline(boolean z) {
                                this.m = z;
                            }

                            public void setHeight(int i) {
                                this.v = i;
                                int i2 = this.mMinHeight;
                                if (i < i2) {
                                    this.v = i2;
                                }
                            }

                            public void setHeightWrapContent(boolean z) {
                                this.mIsHeightWrapContent = z;
                            }

                            public void setHorizontalBiasPercent(float f) {
                                this.x = f;
                            }

                            public void setHorizontalChainStyle(int i) {
                                this.F = i;
                            }

                            public void setHorizontalDimension(int i, int i2) {
                                this.mX = i;
                                int i3 = i2 - i;
                                this.u = i3;
                                int i4 = this.mMinWidth;
                                if (i3 < i4) {
                                    this.u = i4;
                                }
                            }

                            public void setHorizontalDimensionBehaviour(DimensionBehaviour dimensionBehaviour) {
                                this.mListDimensionBehaviors[0] = dimensionBehaviour;
                            }

                            public void setHorizontalMatchStyle(int i, int i2, int i3, float f) {
                                this.mMatchConstraintDefaultWidth = i;
                                this.mMatchConstraintMinWidth = i2;
                                if (i3 == Integer.MAX_VALUE) {
                                    i3 = 0;
                                }
                                this.mMatchConstraintMaxWidth = i3;
                                this.mMatchConstraintPercentWidth = f;
                                if (f <= qf.HUE_RED || f >= 1.0f || i != 0) {
                                    return;
                                }
                                this.mMatchConstraintDefaultWidth = 2;
                            }

                            public void setHorizontalWeight(float f) {
                                this.mWeight[0] = f;
                            }

                            public void setInBarrier(int i, boolean z) {
                                this.t[i] = z;
                            }

                            public void setInPlaceholder(boolean z) {
                                this.n = z;
                            }

                            public void setInVirtualLayout(boolean z) {
                                this.o = z;
                            }

                            public void setLastMeasureSpec(int i, int i2) {
                                this.p = i;
                                this.q = i2;
                                setMeasureRequested(false);
                            }

                            public void setLength(int i, int i2) {
                                if (i2 == 0) {
                                    setWidth(i);
                                } else if (i2 == 1) {
                                    setHeight(i);
                                }
                            }

                            public void setMaxHeight(int i) {
                                this.l[1] = i;
                            }

                            public void setMaxWidth(int i) {
                                this.l[0] = i;
                            }

                            public void setMeasureRequested(boolean z) {
                                this.a = z;
                            }

                            public void setMinHeight(int i) {
                                if (i < 0) {
                                    this.mMinHeight = 0;
                                } else {
                                    this.mMinHeight = i;
                                }
                            }

                            public void setMinWidth(int i) {
                                if (i < 0) {
                                    this.mMinWidth = 0;
                                } else {
                                    this.mMinWidth = i;
                                }
                            }

                            public void setOffset(int i, int i2) {
                                this.mOffsetX = i;
                                this.mOffsetY = i2;
                            }

                            public void setOrigin(int i, int i2) {
                                this.mX = i;
                                this.mY = i2;
                            }

                            public void setParent(ConstraintWidget constraintWidget) {
                                this.mParent = constraintWidget;
                            }

                            public void setType(String str) {
                                this.E = str;
                            }

                            public void setVerticalBiasPercent(float f) {
                                this.y = f;
                            }

                            public void setVerticalChainStyle(int i) {
                                this.G = i;
                            }

                            public void setVerticalDimension(int i, int i2) {
                                this.mY = i;
                                int i3 = i2 - i;
                                this.v = i3;
                                int i4 = this.mMinHeight;
                                if (i3 < i4) {
                                    this.v = i4;
                                }
                            }

                            public void setVerticalDimensionBehaviour(DimensionBehaviour dimensionBehaviour) {
                                this.mListDimensionBehaviors[1] = dimensionBehaviour;
                            }

                            public void setVerticalMatchStyle(int i, int i2, int i3, float f) {
                                this.mMatchConstraintDefaultHeight = i;
                                this.mMatchConstraintMinHeight = i2;
                                if (i3 == Integer.MAX_VALUE) {
                                    i3 = 0;
                                }
                                this.mMatchConstraintMaxHeight = i3;
                                this.mMatchConstraintPercentHeight = f;
                                if (f <= qf.HUE_RED || f >= 1.0f || i != 0) {
                                    return;
                                }
                                this.mMatchConstraintDefaultHeight = 2;
                            }

                            public void setVerticalWeight(float f) {
                                this.mWeight[1] = f;
                            }

                            public void setVisibility(int i) {
                                this.B = i;
                            }

                            public void setWidth(int i) {
                                this.u = i;
                                int i2 = this.mMinWidth;
                                if (i < i2) {
                                    this.u = i2;
                                }
                            }

                            public void setWidthWrapContent(boolean z) {
                                this.mIsWidthWrapContent = z;
                            }

                            public void setWrapBehaviorInParent(int i) {
                                if (i < 0 || i > 3) {
                                    return;
                                }
                                this.i = i;
                            }

                            public void setX(int i) {
                                this.mX = i;
                            }

                            public void setY(int i) {
                                this.mY = i;
                            }

                            public void setupDimensionRatio(boolean z, boolean z2, boolean z3, boolean z4) {
                                int i = this.j;
                                if (i == -1) {
                                    if (z3 && !z4) {
                                        this.j = 0;
                                        i = 0;
                                    } else if (!z3 && z4) {
                                        this.j = 1;
                                        if (this.mDimensionRatioSide == -1) {
                                            this.k = 1.0f / this.k;
                                        }
                                        i = 1;
                                    }
                                }
                                if (i == 0 && (!this.mTop.isConnected() || !this.mBottom.isConnected())) {
                                    this.j = 1;
                                } else if (this.j == 1 && (!this.mLeft.isConnected() || !this.mRight.isConnected())) {
                                    this.j = 0;
                                }
                                if (this.j == -1 && (!this.mTop.isConnected() || !this.mBottom.isConnected() || !this.mLeft.isConnected() || !this.mRight.isConnected())) {
                                    if (this.mTop.isConnected() && this.mBottom.isConnected()) {
                                        this.j = 0;
                                    } else if (this.mLeft.isConnected() && this.mRight.isConnected()) {
                                        this.k = 1.0f / this.k;
                                        this.j = 1;
                                    }
                                }
                                if (this.j == -1) {
                                    int i2 = this.mMatchConstraintMinWidth;
                                    if (i2 > 0 && this.mMatchConstraintMinHeight == 0) {
                                        this.j = 0;
                                    } else {
                                        if (i2 != 0 || this.mMatchConstraintMinHeight <= 0) {
                                            return;
                                        }
                                        this.k = 1.0f / this.k;
                                        this.j = 1;
                                    }
                                }
                            }

                            public String toString() {
                                StringBuilder sb = new StringBuilder(this.E != null ? b2.s(new StringBuilder("type: "), this.E, " ") : "");
                                sb.append(this.D != null ? b2.s(new StringBuilder("id: "), this.D, " ") : "");
                                sb.append("(");
                                sb.append(this.mX);
                                sb.append(", ");
                                sb.append(this.mY);
                                sb.append(") - (");
                                sb.append(this.u);
                                sb.append(" x ");
                                return b2.r(sb, ")", this.v);
                            }

                            public void updateFromRuns(boolean z, boolean z2) {
                                int i;
                                int i2;
                                boolean zIsResolved = z & this.mHorizontalRun.isResolved();
                                boolean zIsResolved2 = z2 & this.mVerticalRun.isResolved();
                                HorizontalWidgetRun horizontalWidgetRun = this.mHorizontalRun;
                                int i3 = horizontalWidgetRun.start.value;
                                VerticalWidgetRun verticalWidgetRun = this.mVerticalRun;
                                int i4 = verticalWidgetRun.start.value;
                                int i5 = horizontalWidgetRun.end.value;
                                int i6 = verticalWidgetRun.end.value;
                                int i7 = i6 - i4;
                                if (i5 - i3 < 0 || i7 < 0 || i3 == Integer.MIN_VALUE || i3 == Integer.MAX_VALUE || i4 == Integer.MIN_VALUE || i4 == Integer.MAX_VALUE || i5 == Integer.MIN_VALUE || i5 == Integer.MAX_VALUE || i6 == Integer.MIN_VALUE || i6 == Integer.MAX_VALUE) {
                                    i5 = 0;
                                    i3 = 0;
                                    i6 = 0;
                                    i4 = 0;
                                }
                                int i8 = i5 - i3;
                                int i9 = i6 - i4;
                                if (zIsResolved) {
                                    this.mX = i3;
                                }
                                if (zIsResolved2) {
                                    this.mY = i4;
                                }
                                if (this.B == 8) {
                                    this.u = 0;
                                    this.v = 0;
                                    return;
                                }
                                if (zIsResolved) {
                                    if (this.mListDimensionBehaviors[0] == DimensionBehaviour.FIXED && i8 < (i2 = this.u)) {
                                        i8 = i2;
                                    }
                                    this.u = i8;
                                    int i10 = this.mMinWidth;
                                    if (i8 < i10) {
                                        this.u = i10;
                                    }
                                }
                                if (zIsResolved2) {
                                    if (this.mListDimensionBehaviors[1] == DimensionBehaviour.FIXED && i9 < (i = this.v)) {
                                        i9 = i;
                                    }
                                    this.v = i9;
                                    int i11 = this.mMinHeight;
                                    if (i9 < i11) {
                                        this.v = i11;
                                    }
                                }
                            }

                            public void updateFromSolver(LinearSystem linearSystem, boolean z) {
                                VerticalWidgetRun verticalWidgetRun;
                                HorizontalWidgetRun horizontalWidgetRun;
                                int objectVariableValue = linearSystem.getObjectVariableValue(this.mLeft);
                                int objectVariableValue2 = linearSystem.getObjectVariableValue(this.mTop);
                                int objectVariableValue3 = linearSystem.getObjectVariableValue(this.mRight);
                                int objectVariableValue4 = linearSystem.getObjectVariableValue(this.mBottom);
                                if (z && (horizontalWidgetRun = this.mHorizontalRun) != null) {
                                    DependencyNode dependencyNode = horizontalWidgetRun.start;
                                    if (dependencyNode.resolved) {
                                        DependencyNode dependencyNode2 = horizontalWidgetRun.end;
                                        if (dependencyNode2.resolved) {
                                            objectVariableValue = dependencyNode.value;
                                            objectVariableValue3 = dependencyNode2.value;
                                        }
                                    }
                                }
                                if (z && (verticalWidgetRun = this.mVerticalRun) != null) {
                                    DependencyNode dependencyNode3 = verticalWidgetRun.start;
                                    if (dependencyNode3.resolved) {
                                        DependencyNode dependencyNode4 = verticalWidgetRun.end;
                                        if (dependencyNode4.resolved) {
                                            objectVariableValue2 = dependencyNode3.value;
                                            objectVariableValue4 = dependencyNode4.value;
                                        }
                                    }
                                }
                                int i = objectVariableValue4 - objectVariableValue2;
                                if (objectVariableValue3 - objectVariableValue < 0 || i < 0 || objectVariableValue == Integer.MIN_VALUE || objectVariableValue == Integer.MAX_VALUE || objectVariableValue2 == Integer.MIN_VALUE || objectVariableValue2 == Integer.MAX_VALUE || objectVariableValue3 == Integer.MIN_VALUE || objectVariableValue3 == Integer.MAX_VALUE || objectVariableValue4 == Integer.MIN_VALUE || objectVariableValue4 == Integer.MAX_VALUE) {
                                    objectVariableValue = 0;
                                    objectVariableValue4 = 0;
                                    objectVariableValue2 = 0;
                                    objectVariableValue3 = 0;
                                }
                                setFrame(objectVariableValue, objectVariableValue2, objectVariableValue3, objectVariableValue4);
                            }

                            public void setFrame(int i, int i2, int i3) {
                                if (i3 == 0) {
                                    setHorizontalDimension(i, i2);
                                } else if (i3 == 1) {
                                    setVerticalDimension(i, i2);
                                }
                            }

                            public void setDimensionRatio(float f, int i) {
                                this.mDimensionRatio = f;
                                this.mDimensionRatioSide = i;
                            }

                            private void getSceneString(StringBuilder sb, String str, int i, int i2, int i3, int i4, int i5, int i6, float f, DimensionBehaviour dimensionBehaviour, float f2) {
                                sb.append(str);
                                sb.append(" :  {\n");
                                String string = dimensionBehaviour.toString();
                                if (!DimensionBehaviour.FIXED.toString().equals(string)) {
                                    sb.append("      behavior");
                                    sb.append(" :   ");
                                    sb.append(string);
                                    sb.append(",\n");
                                }
                                e(i, 0, "      size", sb);
                                e(i2, 0, "      min", sb);
                                e(i3, Integer.MAX_VALUE, "      max", sb);
                                e(i5, 0, "      matchMin", sb);
                                e(i6, 0, "      matchDef", sb);
                                f(sb, "      matchPercent", f, 1.0f);
                                sb.append("    },\n");
                            }

                            private void getSceneString(StringBuilder sb, String str, ConstraintAnchor constraintAnchor) {
                                if (constraintAnchor.mTarget == null) {
                                    return;
                                }
                                sb.append("    ");
                                sb.append(str);
                                sb.append(" : [ '");
                                sb.append(constraintAnchor.mTarget);
                                sb.append("'");
                                if (constraintAnchor.d != Integer.MIN_VALUE || constraintAnchor.mMargin != 0) {
                                    sb.append(",");
                                    sb.append(constraintAnchor.mMargin);
                                    if (constraintAnchor.d != Integer.MIN_VALUE) {
                                        sb.append(",");
                                        sb.append(constraintAnchor.d);
                                        sb.append(",");
                                    }
                                }
                                sb.append(" ] ,\n");
                            }

                            public ConstraintWidget() {
                                this.measured = false;
                                this.run = new WidgetRun[2];
                                this.mHorizontalRun = null;
                                this.mVerticalRun = null;
                                this.isTerminalWidget = new boolean[]{true, true};
                                this.a = true;
                                this.b = true;
                                this.c = -1;
                                this.d = -1;
                                this.frame = new WidgetFrame(this);
                                this.e = false;
                                this.f = false;
                                this.g = false;
                                this.h = false;
                                this.mHorizontalResolution = -1;
                                this.mVerticalResolution = -1;
                                this.i = 0;
                                this.mMatchConstraintDefaultWidth = 0;
                                this.mMatchConstraintDefaultHeight = 0;
                                this.mResolvedMatchConstraintDefault = new int[2];
                                this.mMatchConstraintMinWidth = 0;
                                this.mMatchConstraintMaxWidth = 0;
                                this.mMatchConstraintPercentWidth = 1.0f;
                                this.mMatchConstraintMinHeight = 0;
                                this.mMatchConstraintMaxHeight = 0;
                                this.mMatchConstraintPercentHeight = 1.0f;
                                this.j = -1;
                                this.k = 1.0f;
                                this.l = new int[]{Integer.MAX_VALUE, Integer.MAX_VALUE};
                                this.mCircleConstraintAngle = Float.NaN;
                                this.m = false;
                                this.o = false;
                                this.p = 0;
                                this.q = 0;
                                this.mLeft = new ConstraintAnchor(this, ConstraintAnchor.Type.LEFT);
                                this.mTop = new ConstraintAnchor(this, ConstraintAnchor.Type.TOP);
                                this.mRight = new ConstraintAnchor(this, ConstraintAnchor.Type.RIGHT);
                                this.mBottom = new ConstraintAnchor(this, ConstraintAnchor.Type.BOTTOM);
                                this.mBaseline = new ConstraintAnchor(this, ConstraintAnchor.Type.BASELINE);
                                this.r = new ConstraintAnchor(this, ConstraintAnchor.Type.CENTER_X);
                                this.s = new ConstraintAnchor(this, ConstraintAnchor.Type.CENTER_Y);
                                ConstraintAnchor constraintAnchor = new ConstraintAnchor(this, ConstraintAnchor.Type.CENTER);
                                this.mCenter = constraintAnchor;
                                this.mListAnchors = new ConstraintAnchor[]{this.mLeft, this.mRight, this.mTop, this.mBottom, this.mBaseline, constraintAnchor};
                                this.mAnchors = new ArrayList<>();
                                this.t = new boolean[2];
                                DimensionBehaviour dimensionBehaviour = DimensionBehaviour.FIXED;
                                this.mListDimensionBehaviors = new DimensionBehaviour[]{dimensionBehaviour, dimensionBehaviour};
                                this.mParent = null;
                                this.u = 0;
                                this.v = 0;
                                this.mDimensionRatio = qf.HUE_RED;
                                this.mDimensionRatioSide = -1;
                                this.mX = 0;
                                this.mY = 0;
                                this.mOffsetX = 0;
                                this.mOffsetY = 0;
                                this.w = 0;
                                float f = DEFAULT_BIAS;
                                this.x = f;
                                this.y = f;
                                this.A = 0;
                                this.B = 0;
                                this.C = false;
                                this.D = null;
                                this.E = null;
                                this.F = 0;
                                this.G = 0;
                                this.mWeight = new float[]{-1.0f, -1.0f};
                                this.mListNextMatchConstraintsWidget = new ConstraintWidget[]{null, null};
                                this.mNextChainWidget = new ConstraintWidget[]{null, null};
                                this.H = null;
                                this.I = null;
                                this.horizontalGroup = -1;
                                this.verticalGroup = -1;
                                a();
                            }

                            public ConstraintWidget(int i, int i2, int i3, int i4) {
                                this.measured = false;
                                this.run = new WidgetRun[2];
                                this.mHorizontalRun = null;
                                this.mVerticalRun = null;
                                this.isTerminalWidget = new boolean[]{true, true};
                                this.a = true;
                                this.b = true;
                                this.c = -1;
                                this.d = -1;
                                this.frame = new WidgetFrame(this);
                                this.e = false;
                                this.f = false;
                                this.g = false;
                                this.h = false;
                                this.mHorizontalResolution = -1;
                                this.mVerticalResolution = -1;
                                this.i = 0;
                                this.mMatchConstraintDefaultWidth = 0;
                                this.mMatchConstraintDefaultHeight = 0;
                                this.mResolvedMatchConstraintDefault = new int[2];
                                this.mMatchConstraintMinWidth = 0;
                                this.mMatchConstraintMaxWidth = 0;
                                this.mMatchConstraintPercentWidth = 1.0f;
                                this.mMatchConstraintMinHeight = 0;
                                this.mMatchConstraintMaxHeight = 0;
                                this.mMatchConstraintPercentHeight = 1.0f;
                                this.j = -1;
                                this.k = 1.0f;
                                this.l = new int[]{Integer.MAX_VALUE, Integer.MAX_VALUE};
                                this.mCircleConstraintAngle = Float.NaN;
                                this.m = false;
                                this.o = false;
                                this.p = 0;
                                this.q = 0;
                                this.mLeft = new ConstraintAnchor(this, ConstraintAnchor.Type.LEFT);
                                this.mTop = new ConstraintAnchor(this, ConstraintAnchor.Type.TOP);
                                this.mRight = new ConstraintAnchor(this, ConstraintAnchor.Type.RIGHT);
                                this.mBottom = new ConstraintAnchor(this, ConstraintAnchor.Type.BOTTOM);
                                this.mBaseline = new ConstraintAnchor(this, ConstraintAnchor.Type.BASELINE);
                                this.r = new ConstraintAnchor(this, ConstraintAnchor.Type.CENTER_X);
                                this.s = new ConstraintAnchor(this, ConstraintAnchor.Type.CENTER_Y);
                                ConstraintAnchor constraintAnchor = new ConstraintAnchor(this, ConstraintAnchor.Type.CENTER);
                                this.mCenter = constraintAnchor;
                                this.mListAnchors = new ConstraintAnchor[]{this.mLeft, this.mRight, this.mTop, this.mBottom, this.mBaseline, constraintAnchor};
                                this.mAnchors = new ArrayList<>();
                                this.t = new boolean[2];
                                DimensionBehaviour dimensionBehaviour = DimensionBehaviour.FIXED;
                                this.mListDimensionBehaviors = new DimensionBehaviour[]{dimensionBehaviour, dimensionBehaviour};
                                this.mParent = null;
                                this.mDimensionRatio = qf.HUE_RED;
                                this.mDimensionRatioSide = -1;
                                this.mOffsetX = 0;
                                this.mOffsetY = 0;
                                this.w = 0;
                                float f = DEFAULT_BIAS;
                                this.x = f;
                                this.y = f;
                                this.A = 0;
                                this.B = 0;
                                this.C = false;
                                this.D = null;
                                this.E = null;
                                this.F = 0;
                                this.G = 0;
                                this.mWeight = new float[]{-1.0f, -1.0f};
                                this.mListNextMatchConstraintsWidget = new ConstraintWidget[]{null, null};
                                this.mNextChainWidget = new ConstraintWidget[]{null, null};
                                this.H = null;
                                this.I = null;
                                this.horizontalGroup = -1;
                                this.verticalGroup = -1;
                                this.mX = i;
                                this.mY = i2;
                                this.u = i3;
                                this.v = i4;
                                a();
                            }

                            public ConstraintWidget(String str, int i, int i2, int i3, int i4) {
                                this(i, i2, i3, i4);
                                setDebugName(str);
                            }

                            public ConstraintWidget(int i, int i2) {
                                this(0, 0, i, i2);
                            }

                            public ConstraintWidget(String str, int i, int i2) {
                                this(i, i2);
                                setDebugName(str);
                            }

                            public void connect(ConstraintAnchor.Type type, ConstraintWidget constraintWidget, ConstraintAnchor.Type type2) {
                                connect(type, constraintWidget, type2, 0);
                            }

                            public void connect(ConstraintAnchor constraintAnchor, ConstraintAnchor constraintAnchor2, int i) {
                                if (constraintAnchor.getOwner() == this) {
                                    connect(constraintAnchor.getType(), constraintAnchor2.getOwner(), constraintAnchor2.getType(), i);
                                }
                            }
                        }
