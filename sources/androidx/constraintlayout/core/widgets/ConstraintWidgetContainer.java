package androidx.constraintlayout.core.widgets;

import androidx.constraintlayout.core.LinearSystem;
import androidx.constraintlayout.core.Metrics;
import androidx.constraintlayout.core.widgets.analyzer.BasicMeasure;
import androidx.constraintlayout.core.widgets.analyzer.DependencyGraph;
import androidx.constraintlayout.core.widgets.analyzer.Direct;
import androidx.constraintlayout.core.widgets.analyzer.Grouping;
import defpackage.qf;
import java.lang.ref.WeakReference;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashSet;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ConstraintWidgetContainer extends WidgetContainer {
    public final BasicMeasure J;
    public int K;
    public boolean L;
    public int M;
    public int N;
    public ChainHead[] O;
    public ChainHead[] P;
    public int Q;
    public boolean R;
    public boolean S;
    public WeakReference T;
    public WeakReference U;
    public WeakReference V;
    public WeakReference W;
    public final HashSet X;
    public DependencyGraph mDependencyGraph;
    public boolean mGroupsWrapOptimized;
    public int mHorizontalChainsSize;
    public boolean mHorizontalWrapOptimized;
    public BasicMeasure.Measure mMeasure;
    protected BasicMeasure.Measurer mMeasurer;
    public Metrics mMetrics;
    public boolean mSkipSolver;
    protected LinearSystem mSystem;
    public int mVerticalChainsSize;
    public boolean mVerticalWrapOptimized;
    public int mWrapFixedHeight;
    public int mWrapFixedWidth;

    public ConstraintWidgetContainer(String str, int i, int i2) {
        super(i, i2);
        this.J = new BasicMeasure(this);
        this.mDependencyGraph = new DependencyGraph(this);
        this.mMeasurer = null;
        this.L = false;
        this.mSystem = new LinearSystem();
        this.mHorizontalChainsSize = 0;
        this.mVerticalChainsSize = 0;
        this.O = new ChainHead[4];
        this.P = new ChainHead[4];
        this.mGroupsWrapOptimized = false;
        this.mHorizontalWrapOptimized = false;
        this.mVerticalWrapOptimized = false;
        this.mWrapFixedWidth = 0;
        this.mWrapFixedHeight = 0;
        this.Q = Optimizer.OPTIMIZATION_STANDARD;
        this.mSkipSolver = false;
        this.R = false;
        this.S = false;
        this.T = null;
        this.U = null;
        this.V = null;
        this.W = null;
        this.X = new HashSet();
        this.mMeasure = new BasicMeasure.Measure();
        setDebugName(str);
    }

    public static boolean measure(int i, ConstraintWidget constraintWidget, BasicMeasure.Measurer measurer, BasicMeasure.Measure measure, int i2) {
        int i3;
        int i4;
        if (measurer == null) {
            return false;
        }
        if (constraintWidget.getVisibility() == 8 || (constraintWidget instanceof Guideline) || (constraintWidget instanceof Barrier)) {
            measure.measuredWidth = 0;
            measure.measuredHeight = 0;
            return false;
        }
        measure.horizontalBehavior = constraintWidget.getHorizontalDimensionBehaviour();
        measure.verticalBehavior = constraintWidget.getVerticalDimensionBehaviour();
        measure.horizontalDimension = constraintWidget.getWidth();
        measure.verticalDimension = constraintWidget.getHeight();
        measure.measuredNeedsSolverPass = false;
        measure.measureStrategy = i2;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour = measure.horizontalBehavior;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour2 = ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT;
        boolean z = dimensionBehaviour == dimensionBehaviour2;
        boolean z2 = measure.verticalBehavior == dimensionBehaviour2;
        boolean z3 = z && constraintWidget.mDimensionRatio > qf.HUE_RED;
        boolean z4 = z2 && constraintWidget.mDimensionRatio > qf.HUE_RED;
        if (z && constraintWidget.hasDanglingDimension(0) && constraintWidget.mMatchConstraintDefaultWidth == 0 && !z3) {
            measure.horizontalBehavior = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
            if (z2 && constraintWidget.mMatchConstraintDefaultHeight == 0) {
                measure.horizontalBehavior = ConstraintWidget.DimensionBehaviour.FIXED;
            }
            z = false;
        }
        if (z2 && constraintWidget.hasDanglingDimension(1) && constraintWidget.mMatchConstraintDefaultHeight == 0 && !z4) {
            measure.verticalBehavior = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
            if (z && constraintWidget.mMatchConstraintDefaultWidth == 0) {
                measure.verticalBehavior = ConstraintWidget.DimensionBehaviour.FIXED;
            }
            z2 = false;
        }
        if (constraintWidget.isResolvedHorizontally()) {
            measure.horizontalBehavior = ConstraintWidget.DimensionBehaviour.FIXED;
            z = false;
        }
        if (constraintWidget.isResolvedVertically()) {
            measure.verticalBehavior = ConstraintWidget.DimensionBehaviour.FIXED;
            z2 = false;
        }
        if (z3) {
            if (constraintWidget.mResolvedMatchConstraintDefault[0] == 4) {
                measure.horizontalBehavior = ConstraintWidget.DimensionBehaviour.FIXED;
            } else if (!z2) {
                ConstraintWidget.DimensionBehaviour dimensionBehaviour3 = measure.verticalBehavior;
                ConstraintWidget.DimensionBehaviour dimensionBehaviour4 = ConstraintWidget.DimensionBehaviour.FIXED;
                if (dimensionBehaviour3 == dimensionBehaviour4) {
                    i4 = measure.verticalDimension;
                } else {
                    measure.horizontalBehavior = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
                    measurer.b(constraintWidget, measure);
                    i4 = measure.measuredHeight;
                }
                measure.horizontalBehavior = dimensionBehaviour4;
                measure.horizontalDimension = (int) (constraintWidget.getDimensionRatio() * i4);
            }
        }
        if (z4) {
            if (constraintWidget.mResolvedMatchConstraintDefault[1] == 4) {
                measure.verticalBehavior = ConstraintWidget.DimensionBehaviour.FIXED;
            } else if (!z) {
                ConstraintWidget.DimensionBehaviour dimensionBehaviour5 = measure.horizontalBehavior;
                ConstraintWidget.DimensionBehaviour dimensionBehaviour6 = ConstraintWidget.DimensionBehaviour.FIXED;
                if (dimensionBehaviour5 == dimensionBehaviour6) {
                    i3 = measure.horizontalDimension;
                } else {
                    measure.verticalBehavior = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
                    measurer.b(constraintWidget, measure);
                    i3 = measure.measuredWidth;
                }
                measure.verticalBehavior = dimensionBehaviour6;
                if (constraintWidget.getDimensionRatioSide() == -1) {
                    measure.verticalDimension = (int) (i3 / constraintWidget.getDimensionRatio());
                } else {
                    measure.verticalDimension = (int) (constraintWidget.getDimensionRatio() * i3);
                }
            }
        }
        measurer.b(constraintWidget, measure);
        constraintWidget.setWidth(measure.measuredWidth);
        constraintWidget.setHeight(measure.measuredHeight);
        constraintWidget.setHasBaseline(measure.measuredHasBaseline);
        constraintWidget.setBaselineDistance(measure.measuredBaseline);
        measure.measureStrategy = BasicMeasure.Measure.SELF_DIMENSIONS;
        return measure.measuredNeedsSolverPass;
    }

    public boolean addChildrenToSolver(LinearSystem linearSystem) {
        ConstraintWidgetContainer constraintWidgetContainer;
        LinearSystem linearSystem2;
        boolean zOptimizeFor = optimizeFor(64);
        addToSolver(linearSystem, zOptimizeFor);
        int size = this.mChildren.size();
        boolean z = false;
        for (int i = 0; i < size; i++) {
            ConstraintWidget constraintWidget = this.mChildren.get(i);
            constraintWidget.setInBarrier(0, false);
            constraintWidget.setInBarrier(1, false);
            if (constraintWidget instanceof Barrier) {
                z = true;
            }
        }
        if (z) {
            for (int i2 = 0; i2 < size; i2++) {
                ConstraintWidget constraintWidget2 = this.mChildren.get(i2);
                if (constraintWidget2 instanceof Barrier) {
                    ((Barrier) constraintWidget2).markWidgets();
                }
            }
        }
        HashSet<ConstraintWidget> hashSet = this.X;
        hashSet.clear();
        for (int i3 = 0; i3 < size; i3++) {
            ConstraintWidget constraintWidget3 = this.mChildren.get(i3);
            constraintWidget3.getClass();
            boolean z2 = constraintWidget3 instanceof VirtualLayout;
            if (z2 || (constraintWidget3 instanceof Guideline)) {
                if (z2) {
                    hashSet.add(constraintWidget3);
                } else {
                    constraintWidget3.addToSolver(linearSystem, zOptimizeFor);
                }
            }
        }
        while (hashSet.size() > 0) {
            int size2 = hashSet.size();
            Iterator<ConstraintWidget> it = hashSet.iterator();
            while (it.hasNext()) {
                VirtualLayout virtualLayout = (VirtualLayout) it.next();
                if (virtualLayout.contains(hashSet)) {
                    virtualLayout.addToSolver(linearSystem, zOptimizeFor);
                    hashSet.remove(virtualLayout);
                    break;
                }
            }
            if (size2 == hashSet.size()) {
                Iterator<ConstraintWidget> it2 = hashSet.iterator();
                while (it2.hasNext()) {
                    it2.next().addToSolver(linearSystem, zOptimizeFor);
                }
                hashSet.clear();
            }
        }
        if (LinearSystem.USE_DEPENDENCY_ORDERING) {
            HashSet<ConstraintWidget> hashSet2 = new HashSet<>();
            for (int i4 = 0; i4 < size; i4++) {
                ConstraintWidget constraintWidget4 = this.mChildren.get(i4);
                constraintWidget4.getClass();
                if (!(constraintWidget4 instanceof VirtualLayout) && !(constraintWidget4 instanceof Guideline)) {
                    hashSet2.add(constraintWidget4);
                }
            }
            constraintWidgetContainer = this;
            linearSystem2 = linearSystem;
            constraintWidgetContainer.addChildrenToSolverByDependency(this, linearSystem2, hashSet2, getHorizontalDimensionBehaviour() == ConstraintWidget.DimensionBehaviour.WRAP_CONTENT ? 0 : 1, false);
            for (ConstraintWidget constraintWidget5 : hashSet2) {
                Optimizer.a(constraintWidgetContainer, linearSystem2, constraintWidget5);
                constraintWidget5.addToSolver(linearSystem2, zOptimizeFor);
            }
        } else {
            constraintWidgetContainer = this;
            linearSystem2 = linearSystem;
            for (int i5 = 0; i5 < size; i5++) {
                ConstraintWidget constraintWidget6 = constraintWidgetContainer.mChildren.get(i5);
                if (constraintWidget6 instanceof ConstraintWidgetContainer) {
                    ConstraintWidget.DimensionBehaviour[] dimensionBehaviourArr = constraintWidget6.mListDimensionBehaviors;
                    ConstraintWidget.DimensionBehaviour dimensionBehaviour = dimensionBehaviourArr[0];
                    ConstraintWidget.DimensionBehaviour dimensionBehaviour2 = dimensionBehaviourArr[1];
                    ConstraintWidget.DimensionBehaviour dimensionBehaviour3 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
                    if (dimensionBehaviour == dimensionBehaviour3) {
                        constraintWidget6.setHorizontalDimensionBehaviour(ConstraintWidget.DimensionBehaviour.FIXED);
                    }
                    if (dimensionBehaviour2 == dimensionBehaviour3) {
                        constraintWidget6.setVerticalDimensionBehaviour(ConstraintWidget.DimensionBehaviour.FIXED);
                    }
                    constraintWidget6.addToSolver(linearSystem2, zOptimizeFor);
                    if (dimensionBehaviour == dimensionBehaviour3) {
                        constraintWidget6.setHorizontalDimensionBehaviour(dimensionBehaviour);
                    }
                    if (dimensionBehaviour2 == dimensionBehaviour3) {
                        constraintWidget6.setVerticalDimensionBehaviour(dimensionBehaviour2);
                    }
                } else {
                    Optimizer.a(constraintWidgetContainer, linearSystem2, constraintWidget6);
                    if (!(constraintWidget6 instanceof VirtualLayout) && !(constraintWidget6 instanceof Guideline)) {
                        constraintWidget6.addToSolver(linearSystem2, zOptimizeFor);
                    }
                }
            }
        }
        if (constraintWidgetContainer.mHorizontalChainsSize > 0) {
            Chain.applyChainConstraints(constraintWidgetContainer, linearSystem2, null, 0);
        }
        if (constraintWidgetContainer.mVerticalChainsSize > 0) {
            Chain.applyChainConstraints(constraintWidgetContainer, linearSystem2, null, 1);
        }
        return true;
    }

    public void addHorizontalWrapMaxVariable(ConstraintAnchor constraintAnchor) {
        WeakReference weakReference = this.W;
        if (weakReference == null || weakReference.get() == null || constraintAnchor.getFinalValue() > ((ConstraintAnchor) this.W.get()).getFinalValue()) {
            this.W = new WeakReference(constraintAnchor);
        }
    }

    public void addHorizontalWrapMinVariable(ConstraintAnchor constraintAnchor) {
        WeakReference weakReference = this.U;
        if (weakReference == null || weakReference.get() == null || constraintAnchor.getFinalValue() > ((ConstraintAnchor) this.U.get()).getFinalValue()) {
            this.U = new WeakReference(constraintAnchor);
        }
    }

    public void defineTerminalWidgets() {
        this.mDependencyGraph.defineTerminalWidgets(getHorizontalDimensionBehaviour(), getVerticalDimensionBehaviour());
    }

    public boolean directMeasure(boolean z) {
        return this.mDependencyGraph.directMeasure(z);
    }

    public boolean directMeasureSetup(boolean z) {
        return this.mDependencyGraph.directMeasureSetup(z);
    }

    public boolean directMeasureWithOrientation(boolean z, int i) {
        return this.mDependencyGraph.directMeasureWithOrientation(z, i);
    }

    public void fillMetrics(Metrics metrics) {
        this.mMetrics = metrics;
        this.mSystem.fillMetrics(metrics);
    }

    public ArrayList<Guideline> getHorizontalGuidelines() {
        ArrayList<Guideline> arrayList = new ArrayList<>();
        int size = this.mChildren.size();
        for (int i = 0; i < size; i++) {
            ConstraintWidget constraintWidget = this.mChildren.get(i);
            if (constraintWidget instanceof Guideline) {
                Guideline guideline = (Guideline) constraintWidget;
                if (guideline.getOrientation() == 0) {
                    arrayList.add(guideline);
                }
            }
        }
        return arrayList;
    }

    public BasicMeasure.Measurer getMeasurer() {
        return this.mMeasurer;
    }

    public int getOptimizationLevel() {
        return this.Q;
    }

    @Override // androidx.constraintlayout.core.widgets.ConstraintWidget
    public final void getSceneString(StringBuilder sb) {
        sb.append(this.stringId + ":{\n");
        StringBuilder sb2 = new StringBuilder("  actualWidth:");
        sb2.append(this.u);
        sb.append(sb2.toString());
        sb.append("\n");
        sb.append("  actualHeight:" + this.v);
        sb.append("\n");
        ArrayList<ConstraintWidget> children = getChildren();
        int size = children.size();
        int i = 0;
        while (i < size) {
            ConstraintWidget constraintWidget = children.get(i);
            i++;
            constraintWidget.getSceneString(sb);
            sb.append(",\n");
        }
        sb.append("}");
    }

    public LinearSystem getSystem() {
        return this.mSystem;
    }

    @Override // androidx.constraintlayout.core.widgets.ConstraintWidget
    public final String getType() {
        return "ConstraintLayout";
    }

    public ArrayList<Guideline> getVerticalGuidelines() {
        ArrayList<Guideline> arrayList = new ArrayList<>();
        int size = this.mChildren.size();
        for (int i = 0; i < size; i++) {
            ConstraintWidget constraintWidget = this.mChildren.get(i);
            if (constraintWidget instanceof Guideline) {
                Guideline guideline = (Guideline) constraintWidget;
                if (guideline.getOrientation() == 1) {
                    arrayList.add(guideline);
                }
            }
        }
        return arrayList;
    }

    public boolean handlesInternalConstraints() {
        return false;
    }

    public final void i(ConstraintWidget constraintWidget, int i) {
        if (i == 0) {
            int i2 = this.mHorizontalChainsSize + 1;
            ChainHead[] chainHeadArr = this.P;
            if (i2 >= chainHeadArr.length) {
                chainHeadArr = (ChainHead[]) Arrays.copyOf(chainHeadArr, chainHeadArr.length * 2);
                this.P = chainHeadArr;
            }
            chainHeadArr[this.mHorizontalChainsSize] = new ChainHead(constraintWidget, 0, isRtl());
            this.mHorizontalChainsSize++;
            return;
        }
        if (i == 1) {
            int i3 = this.mVerticalChainsSize + 1;
            ChainHead[] chainHeadArr2 = this.O;
            if (i3 >= chainHeadArr2.length) {
                chainHeadArr2 = (ChainHead[]) Arrays.copyOf(chainHeadArr2, chainHeadArr2.length * 2);
                this.O = chainHeadArr2;
            }
            chainHeadArr2[this.mVerticalChainsSize] = new ChainHead(constraintWidget, 1, isRtl());
            this.mVerticalChainsSize++;
        }
    }

    public void invalidateGraph() {
        this.mDependencyGraph.invalidateGraph();
    }

    public void invalidateMeasures() {
        this.mDependencyGraph.invalidateMeasures();
    }

    public boolean isHeightMeasuredTooSmall() {
        return this.S;
    }

    public boolean isRtl() {
        return this.L;
    }

    public boolean isWidthMeasuredTooSmall() {
        return this.R;
    }

    /* JADX WARN: Code duplicated, block: B:125:0x024b  */
    /* JADX WARN: Code duplicated, block: B:126:0x0250  */
    /* JADX WARN: Code duplicated, block: B:128:0x0256 A[LOOP:5: B:127:0x0254->B:128:0x0256, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:137:0x0276 A[LOOP:4: B:136:0x0274->B:137:0x0276, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:140:0x02aa  */
    /* JADX WARN: Code duplicated, block: B:142:0x02b0  */
    /* JADX WARN: Code duplicated, block: B:149:0x02de  */
    /* JADX WARN: Code duplicated, block: B:152:0x02fc  */
    /* JADX WARN: Code duplicated, block: B:154:0x030a  */
    /* JADX WARN: Code duplicated, block: B:160:0x032c  */
    /* JADX WARN: Code duplicated, block: B:167:0x034c A[PHI: r0 r13
  0x034c: PHI (r0v20 ??) = (r0v19 ??), (r0v23 ??), (r0v23 ??), (r0v23 ??) binds: [B:153:0x0308, B:162:0x0332, B:163:0x0334, B:165:0x033a] A[DONT_GENERATE, DONT_INLINE]
  0x034c: PHI (r13v9 boolean) = (r13v8 boolean), (r13v11 boolean), (r13v11 boolean), (r13v11 boolean) binds: [B:153:0x0308, B:162:0x0332, B:163:0x0334, B:165:0x033a] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:169:0x0350  */
    /* JADX WARN: Code duplicated, block: B:170:0x0352  */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r0v14 */
    /* JADX WARN: Type inference failed for: r0v16 */
    /* JADX WARN: Type inference failed for: r0v17 */
    /* JADX WARN: Type inference failed for: r0v18 */
    /* JADX WARN: Type inference failed for: r0v19 */
    /* JADX WARN: Type inference failed for: r0v20 */
    /* JADX WARN: Type inference failed for: r0v21 */
    /* JADX WARN: Type inference failed for: r0v23 */
    /* JADX WARN: Type inference failed for: r0v25 */
    /* JADX WARN: Type inference failed for: r0v32 */
    /* JADX WARN: Type inference failed for: r0v34 */
    /* JADX WARN: Type inference failed for: r0v87 */
    /* JADX WARN: Type inference failed for: r0v88 */
    /* JADX WARN: Type inference failed for: r0v89 */
    /* JADX WARN: Type inference failed for: r0v90 */
    /* JADX WARN: Type inference failed for: r0v91 */
    /* JADX WARN: Type inference failed for: r0v92 */
    /* JADX WARN: Type inference failed for: r0v93 */
    /* JADX WARN: Type inference failed for: r0v94 */
    /* JADX WARN: Type inference failed for: r0v95 */
    /* JADX WARN: Type inference failed for: r0v96 */
    /* JADX WARN: Type inference failed for: r0v97 */
    /* JADX WARN: Type inference failed for: r14v0 */
    /* JADX WARN: Type inference failed for: r14v1 */
    /* JADX WARN: Type inference failed for: r14v11 */
    /* JADX WARN: Type inference failed for: r14v12, types: [boolean] */
    /* JADX WARN: Type inference failed for: r14v17 */
    /* JADX WARN: Type inference failed for: r14v18 */
    /* JADX WARN: Type inference failed for: r14v19 */
    /* JADX WARN: Type inference failed for: r14v2 */
    /* JADX WARN: Type inference failed for: r14v3 */
    /* JADX WARN: Type inference failed for: r14v4 */
    /* JADX WARN: Type inference failed for: r14v5 */
    /* JADX WARN: Type inference failed for: r2v12 */
    /* JADX WARN: Type inference failed for: r2v13, types: [boolean] */
    /* JADX WARN: Type inference failed for: r2v16, types: [boolean] */
    /* JADX WARN: Type inference failed for: r2v36 */
    @Override // androidx.constraintlayout.core.widgets.WidgetContainer
    public final void layout() {
        int i;
        int i2;
        boolean z;
        char c;
        char c2;
        boolean z2;
        ?? AddChildrenToSolver;
        LinearSystem linearSystem;
        boolean[] zArr;
        int i3;
        ?? UpdateChildrenFromSolver;
        int iMax;
        boolean z3;
        ?? r0;
        int iMax2;
        boolean z4;
        ?? r1;
        int i4;
        boolean z5;
        ?? r2;
        ?? r14;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour2;
        ?? r3;
        int i5;
        int iMax3;
        int iMax4;
        int iMax5;
        int iMax6;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour3;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour4;
        int i6 = 0;
        this.mX = 0;
        this.mY = 0;
        this.R = false;
        this.S = false;
        int size = this.mChildren.size();
        int iMax7 = Math.max(0, getWidth());
        int iMax8 = Math.max(0, getHeight());
        ConstraintWidget.DimensionBehaviour[] dimensionBehaviourArr = this.mListDimensionBehaviors;
        char c3 = 1;
        ConstraintWidget.DimensionBehaviour dimensionBehaviour5 = dimensionBehaviourArr[1];
        ConstraintWidget.DimensionBehaviour dimensionBehaviour6 = dimensionBehaviourArr[0];
        Metrics metrics = this.mMetrics;
        if (metrics != null) {
            metrics.layouts++;
        }
        if (this.K == 0 && Optimizer.enabled(this.Q, 1)) {
            Direct.solvingPass(this, getMeasurer());
            for (int i7 = 0; i7 < size; i7++) {
                ConstraintWidget constraintWidget = this.mChildren.get(i7);
                if (constraintWidget.isMeasureRequested() && !(constraintWidget instanceof Guideline) && !(constraintWidget instanceof Barrier) && !(constraintWidget instanceof VirtualLayout) && !constraintWidget.isInVirtualLayout()) {
                    ConstraintWidget.DimensionBehaviour dimensionBehaviour7 = constraintWidget.getDimensionBehaviour(0);
                    ConstraintWidget.DimensionBehaviour dimensionBehaviour8 = constraintWidget.getDimensionBehaviour(1);
                    ConstraintWidget.DimensionBehaviour dimensionBehaviour9 = ConstraintWidget.DimensionBehaviour.MATCH_CONSTRAINT;
                    if (dimensionBehaviour7 != dimensionBehaviour9 || constraintWidget.mMatchConstraintDefaultWidth == 1 || dimensionBehaviour8 != dimensionBehaviour9 || constraintWidget.mMatchConstraintDefaultHeight == 1) {
                        measure(0, constraintWidget, this.mMeasurer, new BasicMeasure.Measure(), BasicMeasure.Measure.SELF_DIMENSIONS);
                    }
                }
            }
        }
        char c4 = 2;
        if (size <= 2 || !((dimensionBehaviour6 == (dimensionBehaviour4 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT) || dimensionBehaviour5 == dimensionBehaviour4) && Optimizer.enabled(this.Q, 1024) && Grouping.simpleSolvingPass(this, getMeasurer()))) {
            i = iMax8;
            i2 = iMax7;
            z = false;
        } else {
            if (dimensionBehaviour6 == dimensionBehaviour4) {
                if (iMax7 >= getWidth() || iMax7 <= 0) {
                    iMax7 = getWidth();
                } else {
                    setWidth(iMax7);
                    this.R = true;
                }
            }
            if (dimensionBehaviour5 == dimensionBehaviour4) {
                if (iMax8 >= getHeight() || iMax8 <= 0) {
                    iMax8 = getHeight();
                } else {
                    setHeight(iMax8);
                    this.S = true;
                }
            }
            i = iMax8;
            i2 = iMax7;
            z = true;
        }
        boolean z6 = optimizeFor(64) || optimizeFor(128);
        LinearSystem linearSystem2 = this.mSystem;
        linearSystem2.graphOptimizer = false;
        linearSystem2.newgraphOptimizer = false;
        if (this.Q != 0 && z6) {
            linearSystem2.newgraphOptimizer = true;
        }
        ArrayList<ConstraintWidget> arrayList = this.mChildren;
        ConstraintWidget.DimensionBehaviour horizontalDimensionBehaviour = getHorizontalDimensionBehaviour();
        ConstraintWidget.DimensionBehaviour dimensionBehaviour10 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
        boolean z7 = horizontalDimensionBehaviour == dimensionBehaviour10 || getVerticalDimensionBehaviour() == dimensionBehaviour10;
        this.mHorizontalChainsSize = 0;
        this.mVerticalChainsSize = 0;
        for (int i8 = 0; i8 < size; i8++) {
            ConstraintWidget constraintWidget2 = this.mChildren.get(i8);
            if (constraintWidget2 instanceof WidgetContainer) {
                ((WidgetContainer) constraintWidget2).layout();
            }
        }
        boolean zOptimizeFor = optimizeFor(64);
        boolean z8 = z;
        int i9 = 0;
        ?? r15 = 1;
        boolean z9 = z7;
        while (r15 != 0) {
            int i10 = i9 + 1;
            try {
                this.mSystem.reset();
                this.mHorizontalChainsSize = i6;
                this.mVerticalChainsSize = i6;
                createObjectVariables(this.mSystem);
                int i11 = i6;
                while (i11 < size) {
                    c2 = c4;
                    try {
                        c = c3;
                        try {
                            this.mChildren.get(i11).createObjectVariables(this.mSystem);
                            i11++;
                            c4 = c2;
                            c3 = c;
                        } catch (Exception e) {
                            e = e;
                            z2 = z9;
                            AddChildrenToSolver = r15;
                            e.printStackTrace();
                            System.out.println("EXCEPTION : " + e);
                            linearSystem = this.mSystem;
                            zArr = Optimizer.a;
                            if (AddChildrenToSolver != 0) {
                                UpdateChildrenFromSolver = updateChildrenFromSolver(linearSystem, zArr);
                            } else {
                                updateFromSolver(linearSystem, zOptimizeFor);
                                for (i3 = 0; i3 < size; i3++) {
                                    this.mChildren.get(i3).updateFromSolver(this.mSystem, zOptimizeFor);
                                }
                                UpdateChildrenFromSolver = 0;
                            }
                            if (z2) {
                                iMax3 = 0;
                                iMax4 = 0;
                                for (i5 = 0; i5 < size; i5++) {
                                    ConstraintWidget constraintWidget3 = this.mChildren.get(i5);
                                    iMax3 = Math.max(iMax3, constraintWidget3.getWidth() + constraintWidget3.mX);
                                    iMax4 = Math.max(iMax4, constraintWidget3.getHeight() + constraintWidget3.mY);
                                }
                                iMax5 = Math.max(this.mMinWidth, iMax3);
                                iMax6 = Math.max(this.mMinHeight, iMax4);
                                dimensionBehaviour3 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
                                UpdateChildrenFromSolver = UpdateChildrenFromSolver;
                                z8 = z8;
                                if (dimensionBehaviour6 == dimensionBehaviour3) {
                                    UpdateChildrenFromSolver = UpdateChildrenFromSolver;
                                    z8 = z8;
                                    if (getWidth() < iMax5) {
                                        setWidth(iMax5);
                                        this.mListDimensionBehaviors[0] = dimensionBehaviour3;
                                        char c5 = c;
                                        z8 = c5 == true ? 1 : 0;
                                        UpdateChildrenFromSolver = c5;
                                    }
                                }
                                if (dimensionBehaviour5 == dimensionBehaviour3) {
                                    setHeight(iMax6);
                                    this.mListDimensionBehaviors[c] = dimensionBehaviour3;
                                    UpdateChildrenFromSolver = c;
                                    z8 = UpdateChildrenFromSolver == true ? 1 : 0;
                                }
                            }
                            iMax = Math.max(this.mMinWidth, getWidth());
                            r0 = UpdateChildrenFromSolver;
                            z3 = z8;
                            if (iMax > getWidth()) {
                                setWidth(iMax);
                                this.mListDimensionBehaviors[0] = ConstraintWidget.DimensionBehaviour.FIXED;
                                char c6 = c;
                                z3 = c6 == true ? 1 : 0;
                                r0 = c6;
                            }
                            iMax2 = Math.max(this.mMinHeight, getHeight());
                            r1 = r0;
                            z4 = z3;
                            if (iMax2 > getHeight()) {
                                setHeight(iMax2);
                                this.mListDimensionBehaviors[c] = ConstraintWidget.DimensionBehaviour.FIXED;
                                char c7 = c;
                                z4 = c7 == true ? 1 : 0;
                                r1 = c7;
                            }
                            if (z4) {
                                i4 = 8;
                                r2 = r1;
                                z5 = z4;
                            } else {
                                dimensionBehaviour = this.mListDimensionBehaviors[0];
                                dimensionBehaviour2 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
                                if (dimensionBehaviour == dimensionBehaviour2) {
                                    r3 = c;
                                    r1 = r1;
                                    z4 = z4;
                                } else {
                                    r3 = c;
                                    r1 = r1;
                                    z4 = z4;
                                }
                                if (this.mListDimensionBehaviors[r3] == dimensionBehaviour2) {
                                    i4 = 8;
                                    r2 = r1;
                                    z5 = z4;
                                } else {
                                    i4 = 8;
                                    r2 = r1;
                                    z5 = z4;
                                }
                            }
                            if (i10 > i4) {
                                r14 = 0;
                            } else {
                                r14 = r2;
                            }
                            i9 = i10;
                            c4 = c2;
                            z9 = z2;
                            i6 = 0;
                            c3 = 1;
                            z8 = z5;
                            r15 = r14;
                        }
                    } catch (Exception e2) {
                        e = e2;
                        c = c3;
                    }
                }
                c = c3;
                c2 = c4;
                AddChildrenToSolver = addChildrenToSolver(this.mSystem);
                WeakReference weakReference = this.T;
                if (weakReference == null || weakReference.get() == null) {
                    z2 = z9;
                } else {
                    boolean z10 = z9;
                    try {
                        this.mSystem.addGreaterThan(this.mSystem.createObjectVariable((ConstraintAnchor) this.T.get()), this.mSystem.createObjectVariable(this.mTop), 0, 5);
                        this.T = null;
                        z2 = z10;
                    } catch (Exception e3) {
                        e = e3;
                        AddChildrenToSolver = AddChildrenToSolver;
                        z2 = z10;
                        e.printStackTrace();
                        System.out.println("EXCEPTION : " + e);
                    }
                }
                WeakReference weakReference2 = this.V;
                if (weakReference2 != null && weakReference2.get() != null) {
                    this.mSystem.addGreaterThan(this.mSystem.createObjectVariable(this.mBottom), this.mSystem.createObjectVariable((ConstraintAnchor) this.V.get()), 0, 5);
                    this.V = null;
                }
                WeakReference weakReference3 = this.U;
                if (weakReference3 != null && weakReference3.get() != null) {
                    this.mSystem.addGreaterThan(this.mSystem.createObjectVariable((ConstraintAnchor) this.U.get()), this.mSystem.createObjectVariable(this.mLeft), 0, 5);
                    this.U = null;
                }
                WeakReference weakReference4 = this.W;
                if (weakReference4 != null && weakReference4.get() != null) {
                    this.mSystem.addGreaterThan(this.mSystem.createObjectVariable(this.mRight), this.mSystem.createObjectVariable((ConstraintAnchor) this.W.get()), 0, 5);
                    this.W = null;
                }
                if (AddChildrenToSolver != 0) {
                    this.mSystem.minimize();
                }
            } catch (Exception e4) {
                e = e4;
                c = c3;
                c2 = c4;
            }
            linearSystem = this.mSystem;
            zArr = Optimizer.a;
            if (AddChildrenToSolver != 0) {
                UpdateChildrenFromSolver = updateChildrenFromSolver(linearSystem, zArr);
            } else {
                updateFromSolver(linearSystem, zOptimizeFor);
                while (i3 < size) {
                    this.mChildren.get(i3).updateFromSolver(this.mSystem, zOptimizeFor);
                }
                UpdateChildrenFromSolver = 0;
            }
            if (z2 && i10 < 8 && zArr[c2]) {
                iMax3 = 0;
                iMax4 = 0;
                while (i5 < size) {
                    ConstraintWidget constraintWidget4 = this.mChildren.get(i5);
                    iMax3 = Math.max(iMax3, constraintWidget4.getWidth() + constraintWidget4.mX);
                    iMax4 = Math.max(iMax4, constraintWidget4.getHeight() + constraintWidget4.mY);
                }
                iMax5 = Math.max(this.mMinWidth, iMax3);
                iMax6 = Math.max(this.mMinHeight, iMax4);
                dimensionBehaviour3 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
                UpdateChildrenFromSolver = UpdateChildrenFromSolver;
                z8 = z8;
                if (dimensionBehaviour6 == dimensionBehaviour3) {
                    UpdateChildrenFromSolver = UpdateChildrenFromSolver;
                    z8 = z8;
                    if (getWidth() < iMax5) {
                        setWidth(iMax5);
                        this.mListDimensionBehaviors[0] = dimensionBehaviour3;
                        char c8 = c;
                        z8 = c8 == true ? 1 : 0;
                        UpdateChildrenFromSolver = c8;
                    }
                }
                if (dimensionBehaviour5 == dimensionBehaviour3 && getHeight() < iMax6) {
                    setHeight(iMax6);
                    this.mListDimensionBehaviors[c] = dimensionBehaviour3;
                    UpdateChildrenFromSolver = c;
                    z8 = UpdateChildrenFromSolver == true ? 1 : 0;
                }
            }
            iMax = Math.max(this.mMinWidth, getWidth());
            r0 = UpdateChildrenFromSolver;
            z3 = z8;
            if (iMax > getWidth()) {
                setWidth(iMax);
                this.mListDimensionBehaviors[0] = ConstraintWidget.DimensionBehaviour.FIXED;
                char c9 = c;
                z3 = c9 == true ? 1 : 0;
                r0 = c9;
            }
            iMax2 = Math.max(this.mMinHeight, getHeight());
            r1 = r0;
            z4 = z3;
            if (iMax2 > getHeight()) {
                setHeight(iMax2);
                this.mListDimensionBehaviors[c] = ConstraintWidget.DimensionBehaviour.FIXED;
                char c10 = c;
                z4 = c10 == true ? 1 : 0;
                r1 = c10;
            }
            if (z4) {
                dimensionBehaviour = this.mListDimensionBehaviors[0];
                dimensionBehaviour2 = ConstraintWidget.DimensionBehaviour.WRAP_CONTENT;
                if (dimensionBehaviour == dimensionBehaviour2 || i2 <= 0 || getWidth() <= i2) {
                    r3 = c;
                    r1 = r1;
                    z4 = z4;
                } else {
                    ?? r4 = c;
                    this.R = r4;
                    this.mListDimensionBehaviors[0] = ConstraintWidget.DimensionBehaviour.FIXED;
                    setWidth(i2);
                    boolean z11 = r4 == true ? 1 : 0;
                    z4 = z11 ? 1 : 0;
                    r1 = z11;
                    r3 = r4;
                }
                if (this.mListDimensionBehaviors[r3] == dimensionBehaviour2 || i <= 0 || getHeight() <= i) {
                    i4 = 8;
                    r2 = r1;
                    z5 = z4;
                } else {
                    this.S = r3;
                    this.mListDimensionBehaviors[r3] = ConstraintWidget.DimensionBehaviour.FIXED;
                    setHeight(i);
                    r2 = 1;
                    i4 = 8;
                    z5 = true;
                }
            } else {
                i4 = 8;
                r2 = r1;
                z5 = z4;
            }
            if (i10 > i4) {
                r14 = 0;
            } else {
                r14 = r2;
            }
            i9 = i10;
            c4 = c2;
            z9 = z2;
            i6 = 0;
            c3 = 1;
            z8 = z5;
            r15 = r14;
        }
        this.mChildren = arrayList;
        if (z8) {
            ConstraintWidget.DimensionBehaviour[] dimensionBehaviourArr2 = this.mListDimensionBehaviors;
            dimensionBehaviourArr2[0] = dimensionBehaviour6;
            dimensionBehaviourArr2[1] = dimensionBehaviour5;
        }
        resetSolverVariables(this.mSystem.getCache());
    }

    public boolean optimizeFor(int i) {
        return (this.Q & i) == i;
    }

    @Override // androidx.constraintlayout.core.widgets.WidgetContainer, androidx.constraintlayout.core.widgets.ConstraintWidget
    public final void reset() {
        this.mSystem.reset();
        this.M = 0;
        this.N = 0;
        this.mSkipSolver = false;
        super.reset();
    }

    public void setMeasurer(BasicMeasure.Measurer measurer) {
        this.mMeasurer = measurer;
        this.mDependencyGraph.setMeasurer(measurer);
    }

    public void setOptimizationLevel(int i) {
        this.Q = i;
        LinearSystem.USE_DEPENDENCY_ORDERING = optimizeFor(512);
    }

    public void setPadding(int i, int i2, int i3, int i4) {
        this.M = i;
        this.N = i2;
    }

    public void setPass(int i) {
        this.K = i;
    }

    public void setRtl(boolean z) {
        this.L = z;
    }

    public boolean updateChildrenFromSolver(LinearSystem linearSystem, boolean[] zArr) {
        zArr[2] = false;
        boolean zOptimizeFor = optimizeFor(64);
        updateFromSolver(linearSystem, zOptimizeFor);
        int size = this.mChildren.size();
        boolean z = false;
        for (int i = 0; i < size; i++) {
            ConstraintWidget constraintWidget = this.mChildren.get(i);
            constraintWidget.updateFromSolver(linearSystem, zOptimizeFor);
            if (constraintWidget.hasDimensionOverride()) {
                z = true;
            }
        }
        return z;
    }

    @Override // androidx.constraintlayout.core.widgets.ConstraintWidget
    public final void updateFromRuns(boolean z, boolean z2) {
        super.updateFromRuns(z, z2);
        int size = this.mChildren.size();
        for (int i = 0; i < size; i++) {
            this.mChildren.get(i).updateFromRuns(z, z2);
        }
    }

    public void updateHierarchy() {
        this.J.updateHierarchy(this);
    }

    public ConstraintWidgetContainer(int i, int i2, int i3, int i4) {
        super(i, i2, i3, i4);
        this.J = new BasicMeasure(this);
        this.mDependencyGraph = new DependencyGraph(this);
        this.mMeasurer = null;
        this.L = false;
        this.mSystem = new LinearSystem();
        this.mHorizontalChainsSize = 0;
        this.mVerticalChainsSize = 0;
        this.O = new ChainHead[4];
        this.P = new ChainHead[4];
        this.mGroupsWrapOptimized = false;
        this.mHorizontalWrapOptimized = false;
        this.mVerticalWrapOptimized = false;
        this.mWrapFixedWidth = 0;
        this.mWrapFixedHeight = 0;
        this.Q = Optimizer.OPTIMIZATION_STANDARD;
        this.mSkipSolver = false;
        this.R = false;
        this.S = false;
        this.T = null;
        this.U = null;
        this.V = null;
        this.W = null;
        this.X = new HashSet();
        this.mMeasure = new BasicMeasure.Measure();
    }

    public ConstraintWidgetContainer(int i, int i2) {
        super(i, i2);
        this.J = new BasicMeasure(this);
        this.mDependencyGraph = new DependencyGraph(this);
        this.mMeasurer = null;
        this.L = false;
        this.mSystem = new LinearSystem();
        this.mHorizontalChainsSize = 0;
        this.mVerticalChainsSize = 0;
        this.O = new ChainHead[4];
        this.P = new ChainHead[4];
        this.mGroupsWrapOptimized = false;
        this.mHorizontalWrapOptimized = false;
        this.mVerticalWrapOptimized = false;
        this.mWrapFixedWidth = 0;
        this.mWrapFixedHeight = 0;
        this.Q = Optimizer.OPTIMIZATION_STANDARD;
        this.mSkipSolver = false;
        this.R = false;
        this.S = false;
        this.T = null;
        this.U = null;
        this.V = null;
        this.W = null;
        this.X = new HashSet();
        this.mMeasure = new BasicMeasure.Measure();
    }

    public ConstraintWidgetContainer() {
        this.J = new BasicMeasure(this);
        this.mDependencyGraph = new DependencyGraph(this);
        this.mMeasurer = null;
        this.L = false;
        this.mSystem = new LinearSystem();
        this.mHorizontalChainsSize = 0;
        this.mVerticalChainsSize = 0;
        this.O = new ChainHead[4];
        this.P = new ChainHead[4];
        this.mGroupsWrapOptimized = false;
        this.mHorizontalWrapOptimized = false;
        this.mVerticalWrapOptimized = false;
        this.mWrapFixedWidth = 0;
        this.mWrapFixedHeight = 0;
        this.Q = Optimizer.OPTIMIZATION_STANDARD;
        this.mSkipSolver = false;
        this.R = false;
        this.S = false;
        this.T = null;
        this.U = null;
        this.V = null;
        this.W = null;
        this.X = new HashSet();
        this.mMeasure = new BasicMeasure.Measure();
    }

    public long measure(int i, int i2, int i3, int i4, int i5, int i6, int i7, int i8, int i9) {
        this.M = i8;
        this.N = i9;
        return this.J.solverMeasure(this, i, i8, i9, i2, i3, i4, i5, i6, i7);
    }
}
