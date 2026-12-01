package androidx.window.embedding;

import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import android.content.res.Configuration;
import android.os.Binder;
import android.os.Build;
import android.util.Log;
import android.util.Pair;
import android.view.WindowMetrics;
import androidx.window.WindowSdkExtensions;
import androidx.window.embedding.ActivityFilter;
import androidx.window.embedding.ActivityRule;
import androidx.window.embedding.SplitPairFilter;
import androidx.window.embedding.SplitPairRule;
import androidx.window.embedding.SplitPlaceholderRule;
import androidx.window.extensions.embedding.AnimationBackground;
import androidx.window.extensions.embedding.ParentContainerInfo;
import androidx.window.extensions.embedding.WindowAttributes;
import androidx.window.extensions.layout.WindowLayoutInfo;
import androidx.window.layout.WindowMetricsCalculator;
import androidx.window.reflection.Predicate2;
import defpackage.b2;
import defpackage.b50;
import defpackage.bg2;
import defpackage.cg2;
import defpackage.cy;
import defpackage.dy;
import defpackage.ea1;
import defpackage.ey;
import defpackage.hs;
import defpackage.im0;
import defpackage.jj1;
import defpackage.k30;
import defpackage.m80;
import defpackage.p30;
import defpackage.pj1;
import defpackage.t30;
import defpackage.u30;
import defpackage.ug;
import defpackage.uo;
import defpackage.v20;
import defpackage.wo;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d {
    public static final p30 Companion = new p30();
    public static final String f = pj1.a(d.class).getSimpleName();
    public final hs a;
    public final c b;
    public final t30 c = new t30(this);
    public final u30 d = new u30(this);
    public EmbeddingConfiguration e;

    static {
        new Binder();
    }

    public d(hs hsVar) {
        this.a = hsVar;
        this.b = new c(this, hsVar);
    }

    public static int a() {
        return WindowSdkExtensions.Companion.getInstance().getExtensionVersion();
    }

    public static SplitAttributesCalculatorParams b(androidx.window.extensions.embedding.SplitAttributesCalculatorParams splitAttributesCalculatorParams) {
        WindowMetrics parentWindowMetrics = splitAttributesCalculatorParams.getParentWindowMetrics();
        parentWindowMetrics.getClass();
        Configuration parentConfiguration = splitAttributesCalculatorParams.getParentConfiguration();
        parentConfiguration.getClass();
        WindowLayoutInfo parentWindowLayoutInfo = splitAttributesCalculatorParams.getParentWindowLayoutInfo();
        parentWindowLayoutInfo.getClass();
        androidx.window.extensions.embedding.SplitAttributes defaultSplitAttributes = splitAttributesCalculatorParams.getDefaultSplitAttributes();
        defaultSplitAttributes.getClass();
        boolean zAreDefaultConstraintsSatisfied = splitAttributesCalculatorParams.areDefaultConstraintsSatisfied();
        String splitRuleTag = splitAttributesCalculatorParams.getSplitRuleTag();
        cy.Companion.getClass();
        float fA = (Build.VERSION.SDK_INT >= 34 ? dy.INSTANCE : ey.INSTANCE).a(parentConfiguration, parentWindowMetrics);
        WindowMetricsCalculator.Companion.getClass();
        cg2.Companion.getClass();
        androidx.window.layout.WindowMetrics windowMetricsB = bg2.a().b(parentWindowMetrics, fA);
        m80.INSTANCE.getClass();
        return new SplitAttributesCalculatorParams(windowMetricsB, parentConfiguration, m80.c(windowMetricsB, parentWindowLayoutInfo), h(defaultSplitAttributes), zAreDefaultConstraintsSatisfied, splitRuleTag);
    }

    public static ea1 f(ParentContainerInfo parentContainerInfo) {
        Configuration configuration = parentContainerInfo.getConfiguration();
        configuration.getClass();
        cy.Companion.getClass();
        cy cyVar = Build.VERSION.SDK_INT >= 34 ? dy.INSTANCE : ey.INSTANCE;
        Configuration configuration2 = parentContainerInfo.getConfiguration();
        configuration2.getClass();
        WindowMetrics windowMetrics = parentContainerInfo.getWindowMetrics();
        windowMetrics.getClass();
        float fA = cyVar.a(configuration2, windowMetrics);
        WindowMetricsCalculator.Companion companion = WindowMetricsCalculator.Companion;
        WindowMetrics windowMetrics2 = parentContainerInfo.getWindowMetrics();
        windowMetrics2.getClass();
        companion.getClass();
        cg2.Companion.getClass();
        androidx.window.layout.WindowMetrics windowMetricsB = bg2.a().b(windowMetrics2, fA);
        ug ugVar = new ug(windowMetricsB.getBounds());
        m80 m80Var = m80.INSTANCE;
        WindowLayoutInfo windowLayoutInfo = parentContainerInfo.getWindowLayoutInfo();
        windowLayoutInfo.getClass();
        m80Var.getClass();
        return new ea1(ugVar, m80.c(windowMetricsB, windowLayoutInfo), configuration, fA);
    }

    public static SplitAttributes h(androidx.window.extensions.embedding.SplitAttributes splitAttributes) {
        SplitAttributes.SplitType splitTypeRatio;
        SplitAttributes.LayoutDirection layoutDirection;
        SplitAttributes.Builder builder = new SplitAttributes.Builder();
        androidx.window.extensions.embedding.SplitAttributes.SplitType.RatioSplitType splitType = splitAttributes.getSplitType();
        splitType.getClass();
        if (splitType instanceof androidx.window.extensions.embedding.SplitAttributes.SplitType.HingeSplitType) {
            splitTypeRatio = SplitAttributes.SplitType.SPLIT_TYPE_HINGE;
        } else if (splitType instanceof androidx.window.extensions.embedding.SplitAttributes.SplitType.ExpandContainersSplitType) {
            splitTypeRatio = SplitAttributes.SplitType.SPLIT_TYPE_EXPAND;
        } else {
            if (!(splitType instanceof androidx.window.extensions.embedding.SplitAttributes.SplitType.RatioSplitType)) {
                v20.k(splitType, "Unknown split type: ");
                return null;
            }
            splitTypeRatio = SplitAttributes.SplitType.Companion.ratio(splitType.getRatio());
        }
        SplitAttributes.Builder splitType2 = builder.setSplitType(splitTypeRatio);
        int layoutDirection2 = splitAttributes.getLayoutDirection();
        if (layoutDirection2 == 0) {
            layoutDirection = SplitAttributes.LayoutDirection.LEFT_TO_RIGHT;
        } else if (layoutDirection2 == 1) {
            layoutDirection = SplitAttributes.LayoutDirection.RIGHT_TO_LEFT;
        } else if (layoutDirection2 == 3) {
            layoutDirection = SplitAttributes.LayoutDirection.LOCALE;
        } else if (layoutDirection2 == 4) {
            layoutDirection = SplitAttributes.LayoutDirection.TOP_TO_BOTTOM;
        } else {
            if (layoutDirection2 != 5) {
                jj1.h(b2.j(layoutDirection2, "Unknown layout direction: "));
                return null;
            }
            layoutDirection = SplitAttributes.LayoutDirection.BOTTOM_TO_TOP;
        }
        SplitAttributes.Builder layoutDirection3 = splitType2.setLayoutDirection(layoutDirection);
        if (a() >= 5) {
            AnimationBackground.ColorBackground animationBackground = splitAttributes.getAnimationBackground();
            animationBackground.getClass();
            layoutDirection3.setAnimationParams(animationBackground instanceof AnimationBackground.ColorBackground ? new EmbeddingAnimationParams.Builder().setAnimationBackground(EmbeddingAnimationBackground.Companion.createColorBackground(animationBackground.getColor())).build() : new EmbeddingAnimationParams.Builder().build());
        }
        if (a() >= 6) {
            layoutDirection3.setDividerAttributes(l(splitAttributes.getDividerAttributes()));
        }
        return layoutDirection3.build();
    }

    public static AnimationBackground k(EmbeddingAnimationBackground embeddingAnimationBackground) {
        WindowSdkExtensions.Companion.getInstance().a(5);
        if (embeddingAnimationBackground instanceof EmbeddingAnimationBackground.ColorBackground) {
            AnimationBackground animationBackgroundCreateColorBackground = AnimationBackground.createColorBackground(((EmbeddingAnimationBackground.ColorBackground) embeddingAnimationBackground).getColor());
            animationBackgroundCreateColorBackground.getClass();
            return animationBackgroundCreateColorBackground;
        }
        AnimationBackground animationBackground = AnimationBackground.ANIMATION_BACKGROUND_DEFAULT;
        animationBackground.getClass();
        return animationBackground;
    }

    public static DividerAttributes l(androidx.window.extensions.embedding.DividerAttributes dividerAttributes) {
        WindowSdkExtensions.Companion.getInstance().a(6);
        if (dividerAttributes == null) {
            return DividerAttributes.NO_DIVIDER;
        }
        int dividerType = dividerAttributes.getDividerType();
        if (dividerType == 1) {
            return new DividerAttributes.FixedDividerAttributes.Builder().setWidthDp(dividerAttributes.getWidthDp()).setColor(dividerAttributes.getDividerColor()).build();
        }
        if (dividerType == 2) {
            return new DividerAttributes.DraggableDividerAttributes.Builder().setWidthDp(dividerAttributes.getWidthDp()).setColor(dividerAttributes.getDividerColor()).setDragRange((dividerAttributes.getPrimaryMinRatio() == -1.0f && dividerAttributes.getPrimaryMaxRatio() == -1.0f) ? DividerAttributes.DragRange.DRAG_RANGE_SYSTEM_DEFAULT : new DividerAttributes.DragRange.SplitRatioDragRange(dividerAttributes.getPrimaryMinRatio(), dividerAttributes.getPrimaryMaxRatio())).build();
        }
        Log.w(f, "Unknown divider type " + dividerAttributes + ".dividerType, default to fixed divider type");
        return new DividerAttributes.FixedDividerAttributes.Builder().setWidthDp(dividerAttributes.getWidthDp()).setColor(dividerAttributes.getDividerColor()).build();
    }

    public static androidx.window.extensions.embedding.DividerAttributes m(DividerAttributes dividerAttributes) {
        int i;
        dividerAttributes.getClass();
        WindowSdkExtensions.Companion.getInstance().a(6);
        if (dividerAttributes == DividerAttributes.NO_DIVIDER) {
            return null;
        }
        if (dividerAttributes instanceof DividerAttributes.FixedDividerAttributes) {
            i = 1;
        } else {
            if (!(dividerAttributes instanceof DividerAttributes.DraggableDividerAttributes)) {
                v20.k(dividerAttributes, "Unknown divider attributes ");
                return null;
            }
            i = 2;
        }
        androidx.window.extensions.embedding.DividerAttributes.Builder widthDp = new androidx.window.extensions.embedding.DividerAttributes.Builder(i).setDividerColor(dividerAttributes.getColor()).setWidthDp(dividerAttributes.getWidthDp());
        widthDp.getClass();
        if (dividerAttributes instanceof DividerAttributes.DraggableDividerAttributes) {
            DividerAttributes.DraggableDividerAttributes draggableDividerAttributes = (DividerAttributes.DraggableDividerAttributes) dividerAttributes;
            if (draggableDividerAttributes.getDragRange() instanceof DividerAttributes.DragRange.SplitRatioDragRange) {
                widthDp.setPrimaryMinRatio(((DividerAttributes.DragRange.SplitRatioDragRange) draggableDividerAttributes.getDragRange()).getMinRatio()).setPrimaryMaxRatio(((DividerAttributes.DragRange.SplitRatioDragRange) draggableDividerAttributes.getDragRange()).getMaxRatio());
            }
        }
        if (a() == 7 && dividerAttributes.getWidthDp() == 0) {
            widthDp.setWidthDp(1);
        }
        return widthDp.build();
    }

    public static int n(SplitRule.FinishBehavior finishBehavior) {
        finishBehavior.getClass();
        if (finishBehavior == SplitRule.FinishBehavior.NEVER) {
            return 0;
        }
        if (finishBehavior == SplitRule.FinishBehavior.ALWAYS) {
            return 1;
        }
        if (finishBehavior == SplitRule.FinishBehavior.ADJACENT) {
            return 2;
        }
        v20.k(finishBehavior, "Unknown finish behavior:");
        return 0;
    }

    public static androidx.window.extensions.embedding.SplitAttributes.SplitType s(SplitAttributes.SplitType splitType) {
        if (a() < 2) {
            jj1.h("Failed requirement.");
            return null;
        }
        if (im0.c(splitType, SplitAttributes.SplitType.SPLIT_TYPE_HINGE)) {
            return new androidx.window.extensions.embedding.SplitAttributes.SplitType.HingeSplitType(s(SplitAttributes.SplitType.SPLIT_TYPE_EQUAL));
        }
        if (im0.c(splitType, SplitAttributes.SplitType.SPLIT_TYPE_EXPAND)) {
            return new androidx.window.extensions.embedding.SplitAttributes.SplitType.ExpandContainersSplitType();
        }
        float f2 = splitType.b;
        double d = f2;
        if (d > 0.0d && d < 1.0d) {
            return new androidx.window.extensions.embedding.SplitAttributes.SplitType.RatioSplitType(f2);
        }
        StringBuilder sb = new StringBuilder("Unsupported SplitType: ");
        sb.append(splitType);
        float f3 = splitType.b;
        sb.append(" with value: ");
        sb.append(f3);
        throw new IllegalArgumentException(sb.toString());
    }

    public final SplitInfo c(androidx.window.extensions.embedding.SplitInfo splitInfo) {
        int iA = a();
        if (iA == 1) {
            this.b.getClass();
            return c.f(splitInfo);
        }
        if (iA == 2) {
            return this.c.a(splitInfo);
        }
        if (3 <= iA && iA < 5) {
            return this.d.a(splitInfo);
        }
        androidx.window.extensions.embedding.ActivityStack primaryActivityStack = splitInfo.getPrimaryActivityStack();
        primaryActivityStack.getClass();
        ActivityStack activityStackG = g(primaryActivityStack);
        androidx.window.extensions.embedding.ActivityStack secondaryActivityStack = splitInfo.getSecondaryActivityStack();
        secondaryActivityStack.getClass();
        ActivityStack activityStackG2 = g(secondaryActivityStack);
        androidx.window.extensions.embedding.SplitAttributes splitAttributes = splitInfo.getSplitAttributes();
        splitAttributes.getClass();
        SplitAttributes splitAttributesH = h(splitAttributes);
        androidx.window.extensions.embedding.SplitInfo.Token splitInfoToken = splitInfo.getSplitInfoToken();
        splitInfoToken.getClass();
        return new SplitInfo(activityStackG, activityStackG2, splitAttributesH, splitInfoToken);
    }

    public final ArrayList d(List list) {
        ArrayList arrayList = new ArrayList(wo.z(list, 10));
        Iterator it = list.iterator();
        while (it.hasNext()) {
            arrayList.add(c((androidx.window.extensions.embedding.SplitInfo) it.next()));
        }
        return arrayList;
    }

    public final Set e(Context context, Set set) {
        Class<?> clsLoadClass;
        androidx.window.extensions.embedding.SplitPairRule splitPairRuleJ;
        set.getClass();
        try {
            clsLoadClass = this.a.a.loadClass("java.util.function.Predicate");
            clsLoadClass.getClass();
        } catch (ClassNotFoundException unused) {
            clsLoadClass = null;
        }
        if (clsLoadClass == null) {
            return b50.INSTANCE;
        }
        ArrayList arrayList = new ArrayList(wo.z(set, 10));
        Iterator it = set.iterator();
        while (it.hasNext()) {
            EmbeddingRule embeddingRule = (EmbeddingRule) it.next();
            if (embeddingRule instanceof SplitPairRule) {
                splitPairRuleJ = p(context, (SplitPairRule) embeddingRule, clsLoadClass);
            } else if (embeddingRule instanceof SplitPlaceholderRule) {
                splitPairRuleJ = r(context, (SplitPlaceholderRule) embeddingRule, clsLoadClass);
            } else {
                if (!(embeddingRule instanceof ActivityRule)) {
                    jj1.h("Unsupported rule type");
                    return null;
                }
                splitPairRuleJ = j((ActivityRule) embeddingRule, clsLoadClass);
            }
            arrayList.add((androidx.window.extensions.embedding.EmbeddingRule) splitPairRuleJ);
        }
        return uo.a0(arrayList);
    }

    public final ActivityStack g(androidx.window.extensions.embedding.ActivityStack activityStack) {
        activityStack.getClass();
        int iA = a();
        if (1 <= iA && iA < 5) {
            this.b.getClass();
            return c.e(activityStack);
        }
        List activities = activityStack.getActivities();
        activities.getClass();
        return new ActivityStack(activities, activityStack.isEmpty(), activityStack.getActivityStackToken());
    }

    public final ArrayList i(List list) {
        ArrayList arrayList = new ArrayList(wo.z(list, 10));
        Iterator it = list.iterator();
        while (it.hasNext()) {
            arrayList.add(g((androidx.window.extensions.embedding.ActivityStack) it.next()));
        }
        return arrayList;
    }

    public final androidx.window.extensions.embedding.ActivityRule j(final ActivityRule activityRule, Class cls) {
        if (a() < 2) {
            return this.b.d(activityRule, cls);
        }
        final byte b = 0;
        final byte b2 = 1;
        androidx.window.extensions.embedding.ActivityRule.Builder shouldAlwaysExpand = new androidx.window.extensions.embedding.ActivityRule.Builder(new Predicate2() { // from class: o30
            @Override // androidx.window.reflection.Predicate2
            public final boolean test(Object obj) {
                byte b3 = b;
                ActivityRule activityRule2 = activityRule;
                switch (b3) {
                    case 0:
                        Activity activity = (Activity) obj;
                        activity.getClass();
                        Set<ActivityFilter> filters = activityRule2.getFilters();
                        if (filters == null || !filters.isEmpty()) {
                            Iterator<T> it = filters.iterator();
                            while (it.hasNext()) {
                                if (((ActivityFilter) it.next()).matchesActivity(activity)) {
                                    return true;
                                }
                            }
                        }
                        return false;
                    default:
                        Intent intent = (Intent) obj;
                        intent.getClass();
                        Set<ActivityFilter> filters2 = activityRule2.getFilters();
                        if (filters2 == null || !filters2.isEmpty()) {
                            Iterator<T> it2 = filters2.iterator();
                            while (it2.hasNext()) {
                                if (((ActivityFilter) it2.next()).matchesIntent(intent)) {
                                    return true;
                                }
                            }
                        }
                        return false;
                }
            }
        }, new Predicate2() { // from class: o30
            @Override // androidx.window.reflection.Predicate2
            public final boolean test(Object obj) {
                byte b3 = b2;
                ActivityRule activityRule2 = activityRule;
                switch (b3) {
                    case 0:
                        Activity activity = (Activity) obj;
                        activity.getClass();
                        Set<ActivityFilter> filters = activityRule2.getFilters();
                        if (filters == null || !filters.isEmpty()) {
                            Iterator<T> it = filters.iterator();
                            while (it.hasNext()) {
                                if (((ActivityFilter) it.next()).matchesActivity(activity)) {
                                    return true;
                                }
                            }
                        }
                        return false;
                    default:
                        Intent intent = (Intent) obj;
                        intent.getClass();
                        Set<ActivityFilter> filters2 = activityRule2.getFilters();
                        if (filters2 == null || !filters2.isEmpty()) {
                            Iterator<T> it2 = filters2.iterator();
                            while (it2.hasNext()) {
                                if (((ActivityFilter) it2.next()).matchesIntent(intent)) {
                                    return true;
                                }
                            }
                        }
                        return false;
                }
            }
        }).setShouldAlwaysExpand(activityRule.getAlwaysExpand());
        shouldAlwaysExpand.getClass();
        String tag = activityRule.getTag();
        if (tag != null) {
            shouldAlwaysExpand.setTag(tag);
        }
        androidx.window.extensions.embedding.ActivityRule activityRuleBuild = shouldAlwaysExpand.build();
        activityRuleBuild.getClass();
        return activityRuleBuild;
    }

    public final androidx.window.extensions.embedding.SplitAttributes o(SplitAttributes splitAttributes) {
        int i;
        splitAttributes.getClass();
        if (a() < 2) {
            jj1.h("Failed requirement.");
            return null;
        }
        androidx.window.extensions.embedding.SplitAttributes.Builder splitType = new androidx.window.extensions.embedding.SplitAttributes.Builder().setSplitType(s(splitAttributes.getSplitType()));
        SplitAttributes.LayoutDirection layoutDirection = splitAttributes.getLayoutDirection();
        if (im0.c(layoutDirection, SplitAttributes.LayoutDirection.LOCALE)) {
            i = 3;
        } else if (im0.c(layoutDirection, SplitAttributes.LayoutDirection.LEFT_TO_RIGHT)) {
            i = 0;
        } else if (im0.c(layoutDirection, SplitAttributes.LayoutDirection.RIGHT_TO_LEFT)) {
            i = 1;
        } else if (im0.c(layoutDirection, SplitAttributes.LayoutDirection.TOP_TO_BOTTOM)) {
            i = 4;
        } else {
            if (!im0.c(layoutDirection, SplitAttributes.LayoutDirection.BOTTOM_TO_TOP)) {
                jj1.g(splitAttributes, "Unsupported layoutDirection:", ".layoutDirection");
                return null;
            }
            i = 5;
        }
        androidx.window.extensions.embedding.SplitAttributes.Builder layoutDirection2 = splitType.setLayoutDirection(i);
        layoutDirection2.getClass();
        if (a() >= 5) {
            layoutDirection2.setWindowAttributes(t()).setAnimationBackground(k(splitAttributes.getAnimationParams().getAnimationBackground()));
        }
        if (a() >= 6) {
            layoutDirection2.setDividerAttributes(m(splitAttributes.getDividerAttributes()));
        }
        androidx.window.extensions.embedding.SplitAttributes splitAttributesBuild = layoutDirection2.build();
        splitAttributesBuild.getClass();
        return splitAttributesBuild;
    }

    public final androidx.window.extensions.embedding.SplitPairRule p(Context context, final SplitPairRule splitPairRule, Class cls) {
        if (a() < 2) {
            return this.b.h(context, splitPairRule, cls);
        }
        final byte b = 0;
        Predicate2 predicate2 = new Predicate2() { // from class: n30
            @Override // androidx.window.reflection.Predicate2
            public final boolean test(Object obj) {
                byte b2 = b;
                SplitPairRule splitPairRule2 = splitPairRule;
                Pair pair = (Pair) obj;
                switch (b2) {
                    case 0:
                        pair.getClass();
                        Set<SplitPairFilter> filters = splitPairRule2.getFilters();
                        if (filters == null || !filters.isEmpty()) {
                            for (SplitPairFilter splitPairFilter : filters) {
                                Object obj2 = pair.first;
                                obj2.getClass();
                                Object obj3 = pair.second;
                                obj3.getClass();
                                if (splitPairFilter.matchesActivityPair((Activity) obj2, (Activity) obj3)) {
                                    return true;
                                }
                            }
                        }
                        return false;
                    default:
                        pair.getClass();
                        Set<SplitPairFilter> filters2 = splitPairRule2.getFilters();
                        if (filters2 == null || !filters2.isEmpty()) {
                            for (SplitPairFilter splitPairFilter2 : filters2) {
                                Object obj4 = pair.first;
                                obj4.getClass();
                                Object obj5 = pair.second;
                                obj5.getClass();
                                if (splitPairFilter2.matchesActivityIntentPair((Activity) obj4, (Intent) obj5)) {
                                    return true;
                                }
                            }
                        }
                        return false;
                }
            }
        };
        final byte b2 = 1;
        Predicate2 predicate3 = new Predicate2() { // from class: n30
            @Override // androidx.window.reflection.Predicate2
            public final boolean test(Object obj) {
                byte b3 = b2;
                SplitPairRule splitPairRule2 = splitPairRule;
                Pair pair = (Pair) obj;
                switch (b3) {
                    case 0:
                        pair.getClass();
                        Set<SplitPairFilter> filters = splitPairRule2.getFilters();
                        if (filters == null || !filters.isEmpty()) {
                            for (SplitPairFilter splitPairFilter : filters) {
                                Object obj2 = pair.first;
                                obj2.getClass();
                                Object obj3 = pair.second;
                                obj3.getClass();
                                if (splitPairFilter.matchesActivityPair((Activity) obj2, (Activity) obj3)) {
                                    return true;
                                }
                            }
                        }
                        return false;
                    default:
                        pair.getClass();
                        Set<SplitPairFilter> filters2 = splitPairRule2.getFilters();
                        if (filters2 == null || !filters2.isEmpty()) {
                            for (SplitPairFilter splitPairFilter2 : filters2) {
                                Object obj4 = pair.first;
                                obj4.getClass();
                                Object obj5 = pair.second;
                                obj5.getClass();
                                if (splitPairFilter2.matchesActivityIntentPair((Activity) obj4, (Intent) obj5)) {
                                    return true;
                                }
                            }
                        }
                        return false;
                }
            }
        };
        k30 k30Var = new k30(splitPairRule, context, (byte) 2);
        String tag = splitPairRule.getTag();
        androidx.window.extensions.embedding.SplitPairRule.Builder shouldClearTop = new androidx.window.extensions.embedding.SplitPairRule.Builder(predicate2, predicate3, k30Var).setDefaultSplitAttributes(o(splitPairRule.getDefaultSplitAttributes())).setFinishPrimaryWithSecondary(n(splitPairRule.getFinishPrimaryWithSecondary())).setFinishSecondaryWithPrimary(n(splitPairRule.getFinishSecondaryWithPrimary())).setShouldClearTop(splitPairRule.getClearTop());
        shouldClearTop.getClass();
        if (tag != null) {
            shouldClearTop.setTag(tag);
        }
        androidx.window.extensions.embedding.SplitPairRule splitPairRuleBuild = shouldClearTop.build();
        splitPairRuleBuild.getClass();
        return splitPairRuleBuild;
    }

    public final androidx.window.extensions.embedding.SplitPinRule q(Context context, SplitPinRule splitPinRule) {
        WindowSdkExtensions.Companion.getInstance().a(5);
        androidx.window.extensions.embedding.SplitPinRule.Builder builder = new androidx.window.extensions.embedding.SplitPinRule.Builder(o(splitPinRule.getDefaultSplitAttributes()), new k30(splitPinRule, context, (byte) 0));
        builder.setSticky(splitPinRule.isSticky());
        String tag = splitPinRule.getTag();
        if (tag != null) {
            builder.setTag(tag);
        }
        androidx.window.extensions.embedding.SplitPinRule splitPinRuleBuild = builder.build();
        splitPinRuleBuild.getClass();
        return splitPinRuleBuild;
    }

    public final androidx.window.extensions.embedding.SplitPlaceholderRule r(Context context, final SplitPlaceholderRule splitPlaceholderRule, Class cls) {
        if (a() < 2) {
            return this.b.i(context, splitPlaceholderRule, cls);
        }
        final byte b = 0;
        Predicate2 predicate2 = new Predicate2() { // from class: m30
            @Override // androidx.window.reflection.Predicate2
            public final boolean test(Object obj) {
                byte b2 = b;
                SplitPlaceholderRule splitPlaceholderRule2 = splitPlaceholderRule;
                switch (b2) {
                    case 0:
                        Activity activity = (Activity) obj;
                        activity.getClass();
                        Set<ActivityFilter> filters = splitPlaceholderRule2.getFilters();
                        if (filters == null || !filters.isEmpty()) {
                            Iterator<T> it = filters.iterator();
                            while (it.hasNext()) {
                                if (((ActivityFilter) it.next()).matchesActivity(activity)) {
                                    return true;
                                }
                            }
                        }
                        return false;
                    default:
                        Intent intent = (Intent) obj;
                        intent.getClass();
                        Set<ActivityFilter> filters2 = splitPlaceholderRule2.getFilters();
                        if (filters2 == null || !filters2.isEmpty()) {
                            Iterator<T> it2 = filters2.iterator();
                            while (it2.hasNext()) {
                                if (((ActivityFilter) it2.next()).matchesIntent(intent)) {
                                    return true;
                                }
                            }
                        }
                        return false;
                }
            }
        };
        final byte b2 = 1;
        Predicate2 predicate3 = new Predicate2() { // from class: m30
            @Override // androidx.window.reflection.Predicate2
            public final boolean test(Object obj) {
                byte b3 = b2;
                SplitPlaceholderRule splitPlaceholderRule2 = splitPlaceholderRule;
                switch (b3) {
                    case 0:
                        Activity activity = (Activity) obj;
                        activity.getClass();
                        Set<ActivityFilter> filters = splitPlaceholderRule2.getFilters();
                        if (filters == null || !filters.isEmpty()) {
                            Iterator<T> it = filters.iterator();
                            while (it.hasNext()) {
                                if (((ActivityFilter) it.next()).matchesActivity(activity)) {
                                    return true;
                                }
                            }
                        }
                        return false;
                    default:
                        Intent intent = (Intent) obj;
                        intent.getClass();
                        Set<ActivityFilter> filters2 = splitPlaceholderRule2.getFilters();
                        if (filters2 == null || !filters2.isEmpty()) {
                            Iterator<T> it2 = filters2.iterator();
                            while (it2.hasNext()) {
                                if (((ActivityFilter) it2.next()).matchesIntent(intent)) {
                                    return true;
                                }
                            }
                        }
                        return false;
                }
            }
        };
        k30 k30Var = new k30(splitPlaceholderRule, context, (byte) 1);
        String tag = splitPlaceholderRule.getTag();
        androidx.window.extensions.embedding.SplitPlaceholderRule.Builder finishPrimaryWithPlaceholder = new androidx.window.extensions.embedding.SplitPlaceholderRule.Builder(splitPlaceholderRule.getPlaceholderIntent(), predicate2, predicate3, k30Var).setSticky(splitPlaceholderRule.isSticky()).setDefaultSplitAttributes(o(splitPlaceholderRule.getDefaultSplitAttributes())).setFinishPrimaryWithPlaceholder(n(splitPlaceholderRule.getFinishPrimaryWithPlaceholder()));
        finishPrimaryWithPlaceholder.getClass();
        if (tag != null) {
            finishPrimaryWithPlaceholder.setTag(tag);
        }
        androidx.window.extensions.embedding.SplitPlaceholderRule splitPlaceholderRuleBuild = finishPrimaryWithPlaceholder.build();
        splitPlaceholderRuleBuild.getClass();
        return splitPlaceholderRuleBuild;
    }

    public final WindowAttributes t() {
        WindowSdkExtensions.Companion.getInstance().a(5);
        EmbeddingConfiguration embeddingConfiguration = this.e;
        return new WindowAttributes(im0.c(embeddingConfiguration != null ? embeddingConfiguration.getDimAreaBehavior() : null, EmbeddingConfiguration.DimAreaBehavior.ON_ACTIVITY_STACK) ? 1 : 2);
    }
}
