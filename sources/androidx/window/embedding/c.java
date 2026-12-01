package androidx.window.embedding;

import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import defpackage.hs;
import defpackage.im0;
import defpackage.ln;
import defpackage.my1;
import defpackage.nb;
import defpackage.pj1;
import defpackage.q30;
import defpackage.qf;
import defpackage.r30;
import defpackage.s30;
import defpackage.u0;
import defpackage.z91;
import java.lang.reflect.Constructor;
import java.lang.reflect.InvocationTargetException;
import java.util.List;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c {
    public final hs a;

    public c(d dVar, hs hsVar) {
        this.a = hsVar;
    }

    public static SplitAttributes a(androidx.window.extensions.embedding.SplitInfo splitInfo) {
        splitInfo.getClass();
        SplitAttributes.Builder builder = new SplitAttributes.Builder();
        SplitAttributes.SplitType.Companion companion = SplitAttributes.SplitType.Companion;
        float splitRatio = splitInfo.getSplitRatio();
        companion.getClass();
        SplitAttributes.SplitType splitTypeRatio = SplitAttributes.SplitType.SPLIT_TYPE_EXPAND;
        if (splitRatio != splitTypeRatio.b) {
            splitTypeRatio = companion.ratio(splitRatio);
        }
        return builder.setSplitType(splitTypeRatio).setLayoutDirection(SplitAttributes.LayoutDirection.LOCALE).build();
    }

    public static void b(androidx.window.extensions.embedding.SplitPairRule.Builder builder, SplitAttributes splitAttributes) {
        z91 z91VarG = g(splitAttributes);
        float fFloatValue = ((Number) z91VarG.a).floatValue();
        int iIntValue = ((Number) z91VarG.b).intValue();
        builder.setSplitRatio(fFloatValue);
        builder.setLayoutDirection(iIntValue);
    }

    public static void c(androidx.window.extensions.embedding.SplitPlaceholderRule.Builder builder, SplitAttributes splitAttributes) {
        z91 z91VarG = g(splitAttributes);
        float fFloatValue = ((Number) z91VarG.a).floatValue();
        int iIntValue = ((Number) z91VarG.b).intValue();
        builder.setSplitRatio(fFloatValue);
        builder.setLayoutDirection(iIntValue);
    }

    public static ActivityStack e(androidx.window.extensions.embedding.ActivityStack activityStack) {
        activityStack.getClass();
        List activities = activityStack.getActivities();
        activities.getClass();
        return new ActivityStack(activities, activityStack.isEmpty());
    }

    public static SplitInfo f(androidx.window.extensions.embedding.SplitInfo splitInfo) {
        splitInfo.getClass();
        androidx.window.extensions.embedding.ActivityStack primaryActivityStack = splitInfo.getPrimaryActivityStack();
        primaryActivityStack.getClass();
        ActivityStack activityStackE = e(primaryActivityStack);
        androidx.window.extensions.embedding.ActivityStack secondaryActivityStack = splitInfo.getSecondaryActivityStack();
        secondaryActivityStack.getClass();
        return new SplitInfo(activityStackE, e(secondaryActivityStack), a(splitInfo));
    }

    public static z91 g(SplitAttributes splitAttributes) {
        double d = splitAttributes.getSplitType().b;
        int i = 3;
        if (0.0d <= d && d <= 1.0d && splitAttributes.getSplitType().b != 1.0f) {
            SplitAttributes.LayoutDirection layoutDirection = SplitAttributes.LayoutDirection.LEFT_TO_RIGHT;
            SplitAttributes.LayoutDirection layoutDirection2 = SplitAttributes.LayoutDirection.RIGHT_TO_LEFT;
            SplitAttributes.LayoutDirection layoutDirection3 = SplitAttributes.LayoutDirection.LOCALE;
            if (nb.G(new SplitAttributes.LayoutDirection[]{layoutDirection, layoutDirection2, layoutDirection3}, splitAttributes.getLayoutDirection()) >= 0) {
                Float fValueOf = Float.valueOf(splitAttributes.getSplitType().b);
                SplitAttributes.LayoutDirection layoutDirection4 = splitAttributes.getLayoutDirection();
                if (!im0.c(layoutDirection4, layoutDirection3)) {
                    if (im0.c(layoutDirection4, layoutDirection)) {
                        i = 0;
                    } else {
                        if (!im0.c(layoutDirection4, layoutDirection2)) {
                            my1.k("Unsupported layout direction must be covered in @isSplitAttributesSupported!");
                            return null;
                        }
                        i = 1;
                    }
                }
                return new z91(fValueOf, Integer.valueOf(i));
            }
        }
        return new z91(Float.valueOf(qf.HUE_RED), 3);
    }

    public final androidx.window.extensions.embedding.ActivityRule d(ActivityRule activityRule, Class cls) throws NoSuchMethodException {
        Constructor constructor = androidx.window.extensions.embedding.ActivityRule.Builder.class.getConstructor(cls, cls);
        Set<ActivityFilter> filters = activityRule.getFilters();
        ln lnVarA = pj1.a(Activity.class);
        r30 r30Var = new r30(filters, (byte) 0);
        hs hsVar = this.a;
        androidx.window.extensions.embedding.ActivityRule activityRuleBuild = ((androidx.window.extensions.embedding.ActivityRule.Builder) constructor.newInstance(hsVar.b(lnVarA, r30Var), hsVar.b(pj1.a(Intent.class), new r30(activityRule.getFilters(), (byte) 1)))).setShouldAlwaysExpand(activityRule.getAlwaysExpand()).build();
        activityRuleBuild.getClass();
        return activityRuleBuild;
    }

    public final androidx.window.extensions.embedding.SplitPairRule h(Context context, SplitPairRule splitPairRule, Class cls) throws IllegalAccessException, NoSuchMethodException, InstantiationException, InvocationTargetException {
        Constructor constructor = androidx.window.extensions.embedding.SplitPairRule.Builder.class.getConstructor(cls, cls, cls);
        Set<SplitPairFilter> filters = splitPairRule.getFilters();
        ln lnVarA = pj1.a(Activity.class);
        ln lnVarA2 = pj1.a(Activity.class);
        q30 q30Var = new q30(filters, (byte) 1);
        hs hsVar = this.a;
        Object objNewInstance = constructor.newInstance(hsVar.a(lnVarA, lnVarA2, q30Var), hsVar.a(pj1.a(Activity.class), pj1.a(Intent.class), new q30(splitPairRule.getFilters(), (byte) 0)), hsVar.b(pj1.a(u0.o()), new s30(splitPairRule, context)));
        objNewInstance.getClass();
        androidx.window.extensions.embedding.SplitPairRule.Builder builder = (androidx.window.extensions.embedding.SplitPairRule.Builder) objNewInstance;
        b(builder, splitPairRule.getDefaultSplitAttributes());
        androidx.window.extensions.embedding.SplitPairRule splitPairRuleBuild = builder.setShouldClearTop(splitPairRule.getClearTop()).setFinishPrimaryWithSecondary(d.n(splitPairRule.getFinishPrimaryWithSecondary())).setFinishSecondaryWithPrimary(d.n(splitPairRule.getFinishSecondaryWithPrimary())).build();
        splitPairRuleBuild.getClass();
        return splitPairRuleBuild;
    }

    public final androidx.window.extensions.embedding.SplitPlaceholderRule i(Context context, SplitPlaceholderRule splitPlaceholderRule, Class cls) throws NoSuchMethodException {
        Constructor constructor = androidx.window.extensions.embedding.SplitPlaceholderRule.Builder.class.getConstructor(Intent.class, cls, cls, cls);
        Intent placeholderIntent = splitPlaceholderRule.getPlaceholderIntent();
        Set<ActivityFilter> filters = splitPlaceholderRule.getFilters();
        ln lnVarA = pj1.a(Activity.class);
        r30 r30Var = new r30(filters, (byte) 0);
        hs hsVar = this.a;
        androidx.window.extensions.embedding.SplitPlaceholderRule.Builder finishPrimaryWithSecondary = ((androidx.window.extensions.embedding.SplitPlaceholderRule.Builder) constructor.newInstance(placeholderIntent, hsVar.b(lnVarA, r30Var), hsVar.b(pj1.a(Intent.class), new r30(splitPlaceholderRule.getFilters(), (byte) 1)), hsVar.b(pj1.a(u0.o()), new s30(splitPlaceholderRule, context)))).setSticky(splitPlaceholderRule.isSticky()).setFinishPrimaryWithSecondary(d.n(splitPlaceholderRule.getFinishPrimaryWithPlaceholder()));
        finishPrimaryWithSecondary.getClass();
        c(finishPrimaryWithSecondary, splitPlaceholderRule.getDefaultSplitAttributes());
        androidx.window.extensions.embedding.SplitPlaceholderRule splitPlaceholderRuleBuild = finishPrimaryWithSecondary.build();
        splitPlaceholderRuleBuild.getClass();
        return splitPlaceholderRuleBuild;
    }
}
