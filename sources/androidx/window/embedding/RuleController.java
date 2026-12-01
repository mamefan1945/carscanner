package androidx.window.embedding;

import android.content.ComponentName;
import android.content.Context;
import android.content.Intent;
import android.content.res.Resources;
import android.content.res.TypedArray;
import android.content.res.XmlResourceParser;
import android.graphics.Color;
import defpackage.ai1;
import defpackage.b50;
import defpackage.jj1;
import defpackage.kt1;
import defpackage.uo;
import java.io.IOException;
import java.util.HashSet;
import java.util.LinkedHashSet;
import java.util.Set;
import org.xmlpull.v1.XmlPullParserException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class RuleController {
    public static final Companion Companion = new Companion(0);
    public final EmbeddingBackend a;

    public RuleController(EmbeddingBackend embeddingBackend) {
        embeddingBackend.getClass();
        this.a = embeddingBackend;
    }

    public static final RuleController getInstance(Context context) {
        return Companion.getInstance(context);
    }

    public static final Set<EmbeddingRule> parseRules(Context context, int i) {
        return Companion.parseRules(context, i);
    }

    public final void addRule(EmbeddingRule embeddingRule) {
        embeddingRule.getClass();
        this.a.s(embeddingRule);
    }

    public final void clearRules() {
        this.a.e(b50.INSTANCE);
    }

    public final Set<EmbeddingRule> getRules() {
        return this.a.l();
    }

    public final void removeRule(EmbeddingRule embeddingRule) {
        embeddingRule.getClass();
        this.a.j(embeddingRule);
    }

    public final void setRules(Set<? extends EmbeddingRule> set) {
        set.getClass();
        this.a.e(set);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final RuleController getInstance(Context context) {
            context.getClass();
            Context applicationContext = context.getApplicationContext();
            EmbeddingBackend.Companion companion = EmbeddingBackend.Companion;
            applicationContext.getClass();
            return new RuleController(companion.getInstance(applicationContext));
        }

        /* JADX WARN: Code duplicated, block: B:20:0x0065 A[FALL_THROUGH] */
        public final Set<EmbeddingRule> parseRules(Context context, int i) throws XmlPullParserException, IOException {
            HashSet hashSet;
            Context context2;
            int i2;
            DividerAttributes dividerAttributesBuild;
            SplitPlaceholderRule splitPlaceholderRuleBuild;
            SplitPairRule splitPairRuleBuild;
            ActivityRule activityRule;
            context.getClass();
            p pVar = p.INSTANCE;
            Context applicationContext = context.getApplicationContext();
            applicationContext.getClass();
            pVar.getClass();
            try {
                XmlResourceParser xml = applicationContext.getResources().getXml(i);
                xml.getClass();
                HashSet hashSet2 = new HashSet();
                int depth = xml.getDepth();
                int next = xml.next();
                SplitPairRule splitPairRule = null;
                ActivityRule activityRule2 = null;
                SplitPlaceholderRule splitPlaceholderRule = null;
                while (next != 1 && (next != 3 || xml.getDepth() > depth)) {
                    if (xml.getEventType() != 2 || "split-config".equals(xml.getName())) {
                        context2 = applicationContext;
                        i2 = depth;
                        next = xml.next();
                    } else {
                        String name = xml.getName();
                        if (name != null) {
                            switch (name.hashCode()) {
                                case 304713008:
                                    context2 = applicationContext;
                                    i2 = depth;
                                    if (name.equals("DividerAttributes")) {
                                        if (splitPairRule == null && splitPlaceholderRule == null) {
                                            jj1.h("Found orphaned DividerAttributes");
                                            return null;
                                        }
                                        TypedArray typedArrayObtainStyledAttributes = context2.getTheme().obtainStyledAttributes(xml, ai1.DividerAttributes, 0, 0);
                                        int i3 = typedArrayObtainStyledAttributes.getInt(ai1.DividerAttributes_embeddingDividerType, 0);
                                        DividerAttributes.Companion companion = DividerAttributes.Companion;
                                        int i4 = ai1.DividerAttributes_dragRangeMinRatio;
                                        boolean zHasValue = typedArrayObtainStyledAttributes.hasValue(i4);
                                        int i5 = ai1.DividerAttributes_dragRangeMaxRatio;
                                        boolean zHasValue2 = typedArrayObtainStyledAttributes.hasValue(i5);
                                        companion.getClass();
                                        if (i3 != 1) {
                                            if (zHasValue) {
                                                jj1.h("Fixed divider does not allow attribute dragRangeMinRatio!");
                                                return null;
                                            }
                                            if (zHasValue2) {
                                                jj1.h("Fixed divider does not allow attribute dragRangeMaxRatio!");
                                                return null;
                                            }
                                        }
                                        int i6 = typedArrayObtainStyledAttributes.getInt(ai1.DividerAttributes_embeddingDividerWidthDp, -1);
                                        int color = typedArrayObtainStyledAttributes.getColor(ai1.DividerAttributes_embeddingDividerColor, -16777216);
                                        float f = typedArrayObtainStyledAttributes.getFloat(i4, -1.0f);
                                        float f2 = typedArrayObtainStyledAttributes.getFloat(i5, -1.0f);
                                        if (i3 == 0) {
                                            dividerAttributesBuild = new DividerAttributes.FixedDividerAttributes.Builder().setWidthDp(i6).setColor(color).build();
                                        } else {
                                            if (i3 != 1) {
                                                throw new IllegalArgumentException("Got unknown divider type " + i3 + '!');
                                            }
                                            DividerAttributes.DraggableDividerAttributes.Builder color2 = new DividerAttributes.DraggableDividerAttributes.Builder().setWidthDp(i6).setColor(color);
                                            if (f == -1.0f || f2 == -1.0f) {
                                                color2.setDragRange(DividerAttributes.DragRange.DRAG_RANGE_SYSTEM_DEFAULT);
                                            } else {
                                                color2.setDragRange(new DividerAttributes.DragRange.SplitRatioDragRange(f, f2));
                                            }
                                            dividerAttributesBuild = color2.build();
                                        }
                                        if (splitPairRule != null) {
                                            hashSet2.remove(splitPairRule);
                                            splitPairRuleBuild = new SplitPairRule.Builder(splitPairRule).setDefaultSplitAttributes(new SplitAttributes.Builder(splitPairRule.getDefaultSplitAttributes()).setDividerAttributes(dividerAttributesBuild).build()).build();
                                            p.a(hashSet2, splitPairRuleBuild);
                                            splitPairRule = splitPairRuleBuild;
                                        } else if (splitPlaceholderRule != null) {
                                            hashSet2.remove(splitPlaceholderRule);
                                            splitPlaceholderRuleBuild = new SplitPlaceholderRule.Builder(splitPlaceholderRule).setDefaultSplitAttributes(new SplitAttributes.Builder(splitPlaceholderRule.getDefaultSplitAttributes()).setDividerAttributes(dividerAttributesBuild).build()).build();
                                            p.a(hashSet2, splitPlaceholderRuleBuild);
                                            splitPlaceholderRule = splitPlaceholderRuleBuild;
                                        }
                                    }
                                    break;
                                case 511422343:
                                    context2 = applicationContext;
                                    i2 = depth;
                                    if (name.equals("ActivityFilter")) {
                                        if (activityRule2 == null && splitPlaceholderRule == null) {
                                            jj1.h("Found orphaned ActivityFilter");
                                            return null;
                                        }
                                        TypedArray typedArrayObtainStyledAttributes2 = context2.getTheme().obtainStyledAttributes(xml, ai1.ActivityFilter, 0, 0);
                                        String string = typedArrayObtainStyledAttributes2.getString(ai1.ActivityFilter_activityName);
                                        String string2 = typedArrayObtainStyledAttributes2.getString(ai1.ActivityFilter_activityAction);
                                        String packageName = context2.getApplicationContext().getPackageName();
                                        packageName.getClass();
                                        ActivityFilter activityFilter = new ActivityFilter(p.b(packageName, string), string2);
                                        if (activityRule2 != null) {
                                            hashSet2.remove(activityRule2);
                                            activityRule = new ActivityRule(activityRule2.getTag(), kt1.z(activityRule2.b, activityFilter), activityRule2.c);
                                            p.a(hashSet2, activityRule);
                                            activityRule2 = activityRule;
                                        } else if (splitPlaceholderRule != null) {
                                            hashSet2.remove(splitPlaceholderRule);
                                            LinkedHashSet linkedHashSet = new LinkedHashSet();
                                            linkedHashSet.addAll(splitPlaceholderRule.h);
                                            linkedHashSet.add(activityFilter);
                                            splitPlaceholderRuleBuild = new SplitPlaceholderRule.Builder(uo.a0(linkedHashSet), splitPlaceholderRule.i).setTag(splitPlaceholderRule.getTag()).setMinWidthDp(splitPlaceholderRule.getMinWidthDp()).setMinHeightDp(splitPlaceholderRule.getMinHeightDp()).setMinSmallestWidthDp(splitPlaceholderRule.getMinSmallestWidthDp()).setMaxAspectRatioInPortrait(splitPlaceholderRule.getMaxAspectRatioInPortrait()).setMaxAspectRatioInLandscape(splitPlaceholderRule.getMaxAspectRatioInLandscape()).setSticky(splitPlaceholderRule.j).setFinishPrimaryWithPlaceholder(splitPlaceholderRule.k).setDefaultSplitAttributes(splitPlaceholderRule.getDefaultSplitAttributes()).build();
                                            p.a(hashSet2, splitPlaceholderRuleBuild);
                                            splitPlaceholderRule = splitPlaceholderRuleBuild;
                                        }
                                    }
                                    break;
                                case 520447504:
                                    context2 = applicationContext;
                                    i2 = depth;
                                    if (name.equals("SplitPairRule")) {
                                        TypedArray typedArrayObtainStyledAttributes3 = context2.getTheme().obtainStyledAttributes(xml, ai1.SplitPairRule, 0, 0);
                                        String string3 = typedArrayObtainStyledAttributes3.getString(ai1.SplitPairRule_tag);
                                        float f3 = typedArrayObtainStyledAttributes3.getFloat(ai1.SplitPairRule_splitRatio, 0.5f);
                                        int integer = typedArrayObtainStyledAttributes3.getInteger(ai1.SplitPairRule_splitMinWidthDp, 600);
                                        int integer2 = typedArrayObtainStyledAttributes3.getInteger(ai1.SplitPairRule_splitMinHeightDp, 600);
                                        int integer3 = typedArrayObtainStyledAttributes3.getInteger(ai1.SplitPairRule_splitMinSmallestWidthDp, 600);
                                        float f4 = typedArrayObtainStyledAttributes3.getFloat(ai1.SplitPairRule_splitMaxAspectRatioInPortrait, SplitRule.SPLIT_MAX_ASPECT_RATIO_PORTRAIT_DEFAULT.b);
                                        float f5 = typedArrayObtainStyledAttributes3.getFloat(ai1.SplitPairRule_splitMaxAspectRatioInLandscape, SplitRule.SPLIT_MAX_ASPECT_RATIO_LANDSCAPE_DEFAULT.b);
                                        int i7 = typedArrayObtainStyledAttributes3.getInt(ai1.SplitPairRule_splitLayoutDirection, SplitAttributes.LayoutDirection.LOCALE.b);
                                        int i8 = typedArrayObtainStyledAttributes3.getInt(ai1.SplitPairRule_finishPrimaryWithSecondary, SplitRule.FinishBehavior.NEVER.b);
                                        int i9 = typedArrayObtainStyledAttributes3.getInt(ai1.SplitPairRule_finishSecondaryWithPrimary, SplitRule.FinishBehavior.ALWAYS.b);
                                        boolean z = typedArrayObtainStyledAttributes3.getBoolean(ai1.SplitPairRule_clearTop, false);
                                        int color3 = typedArrayObtainStyledAttributes3.getColor(ai1.SplitPairRule_animationBackgroundColor, 0);
                                        typedArrayObtainStyledAttributes3.recycle();
                                        SplitAttributes.Builder builder = new SplitAttributes.Builder();
                                        SplitAttributes.SplitType.Companion companion2 = SplitAttributes.SplitType.Companion;
                                        companion2.getClass();
                                        SplitAttributes.SplitType splitTypeRatio = SplitAttributes.SplitType.SPLIT_TYPE_EXPAND;
                                        if (f3 != splitTypeRatio.b) {
                                            splitTypeRatio = companion2.ratio(f3);
                                        }
                                        SplitAttributes.Builder splitType = builder.setSplitType(splitTypeRatio);
                                        SplitAttributes.LayoutDirection.Companion.getClass();
                                        SplitAttributes.Builder layoutDirection = splitType.setLayoutDirection(SplitAttributes.LayoutDirection.Companion.a(i7));
                                        EmbeddingAnimationParams.Builder builder2 = new EmbeddingAnimationParams.Builder();
                                        EmbeddingAnimationBackground.Companion companion3 = EmbeddingAnimationBackground.Companion;
                                        companion3.getClass();
                                        SplitAttributes splitAttributesBuild = layoutDirection.setAnimationParams(builder2.setAnimationBackground(Color.alpha(color3) != 255 ? EmbeddingAnimationBackground.DEFAULT : companion3.createColorBackground(color3)).build()).build();
                                        SplitPairRule.Builder minSmallestWidthDp = new SplitPairRule.Builder(b50.INSTANCE).setTag(string3).setMinWidthDp(integer).setMinHeightDp(integer2).setMinSmallestWidthDp(integer3);
                                        EmbeddingAspectRatio.Companion companion4 = EmbeddingAspectRatio.Companion;
                                        SplitPairRule.Builder maxAspectRatioInLandscape = minSmallestWidthDp.setMaxAspectRatioInPortrait(companion4.a(f4)).setMaxAspectRatioInLandscape(companion4.a(f5));
                                        SplitRule.FinishBehavior.Companion.getClass();
                                        splitPairRuleBuild = maxAspectRatioInLandscape.setFinishPrimaryWithSecondary(SplitRule.FinishBehavior.Companion.a(i8)).setFinishSecondaryWithPrimary(SplitRule.FinishBehavior.Companion.a(i9)).setClearTop(z).setDefaultSplitAttributes(splitAttributesBuild).build();
                                        p.a(hashSet2, splitPairRuleBuild);
                                        activityRule2 = null;
                                        splitPlaceholderRule = null;
                                        splitPairRule = splitPairRuleBuild;
                                    }
                                    break;
                                case 1579230604:
                                    context2 = applicationContext;
                                    i2 = depth;
                                    if (name.equals("SplitPairFilter")) {
                                        if (splitPairRule == null) {
                                            jj1.h("Found orphaned SplitPairFilter outside of SplitPairRule");
                                            return null;
                                        }
                                        TypedArray typedArrayObtainStyledAttributes4 = context2.getTheme().obtainStyledAttributes(xml, ai1.SplitPairFilter, 0, 0);
                                        String string4 = typedArrayObtainStyledAttributes4.getString(ai1.SplitPairFilter_primaryActivityName);
                                        String string5 = typedArrayObtainStyledAttributes4.getString(ai1.SplitPairFilter_secondaryActivityName);
                                        String string6 = typedArrayObtainStyledAttributes4.getString(ai1.SplitPairFilter_secondaryActivityAction);
                                        String packageName2 = context2.getApplicationContext().getPackageName();
                                        packageName2.getClass();
                                        SplitPairFilter splitPairFilter = new SplitPairFilter(p.b(packageName2, string4), p.b(packageName2, string5), string6);
                                        hashSet2.remove(splitPairRule);
                                        LinkedHashSet linkedHashSet2 = new LinkedHashSet();
                                        linkedHashSet2.addAll(splitPairRule.h);
                                        linkedHashSet2.add(splitPairFilter);
                                        splitPairRuleBuild = new SplitPairRule.Builder((Set<SplitPairFilter>) uo.a0(linkedHashSet2)).setTag(splitPairRule.getTag()).setMinWidthDp(splitPairRule.getMinWidthDp()).setMinHeightDp(splitPairRule.getMinHeightDp()).setMinSmallestWidthDp(splitPairRule.getMinSmallestWidthDp()).setMaxAspectRatioInPortrait(splitPairRule.getMaxAspectRatioInPortrait()).setMaxAspectRatioInLandscape(splitPairRule.getMaxAspectRatioInLandscape()).setFinishPrimaryWithSecondary(splitPairRule.i).setFinishSecondaryWithPrimary(splitPairRule.j).setClearTop(splitPairRule.k).setDefaultSplitAttributes(splitPairRule.getDefaultSplitAttributes()).build();
                                        p.a(hashSet2, splitPairRuleBuild);
                                        splitPairRule = splitPairRuleBuild;
                                    }
                                    break;
                                case 1793077963:
                                    context2 = applicationContext;
                                    i2 = depth;
                                    if (name.equals("ActivityRule")) {
                                        TypedArray typedArrayObtainStyledAttributes5 = context2.getTheme().obtainStyledAttributes(xml, ai1.ActivityRule, 0, 0);
                                        String string7 = typedArrayObtainStyledAttributes5.getString(ai1.ActivityRule_tag);
                                        boolean z2 = typedArrayObtainStyledAttributes5.getBoolean(ai1.ActivityRule_alwaysExpand, false);
                                        typedArrayObtainStyledAttributes5.recycle();
                                        ActivityRule.Builder alwaysExpand = new ActivityRule.Builder(b50.INSTANCE).setAlwaysExpand(z2);
                                        if (string7 != null) {
                                            alwaysExpand.setTag(string7);
                                        }
                                        activityRule = alwaysExpand.build();
                                        p.a(hashSet2, activityRule);
                                        splitPairRule = null;
                                        splitPlaceholderRule = null;
                                        activityRule2 = activityRule;
                                    }
                                    break;
                                case 2050988213:
                                    if (name.equals("SplitPlaceholderRule")) {
                                        TypedArray typedArrayObtainStyledAttributes6 = applicationContext.getTheme().obtainStyledAttributes(xml, ai1.SplitPlaceholderRule, 0, 0);
                                        String string8 = typedArrayObtainStyledAttributes6.getString(ai1.SplitPlaceholderRule_tag);
                                        String string9 = typedArrayObtainStyledAttributes6.getString(ai1.SplitPlaceholderRule_placeholderActivityName);
                                        boolean z3 = typedArrayObtainStyledAttributes6.getBoolean(ai1.SplitPlaceholderRule_stickyPlaceholder, false);
                                        int i10 = typedArrayObtainStyledAttributes6.getInt(ai1.SplitPlaceholderRule_finishPrimaryWithPlaceholder, SplitRule.FinishBehavior.ALWAYS.b);
                                        if (i10 == SplitRule.FinishBehavior.NEVER.b) {
                                            jj1.h("Never is not a valid configuration for Placeholder activities. Please use FINISH_ALWAYS or FINISH_ADJACENT instead or refer to the current API");
                                            return null;
                                        }
                                        float f6 = typedArrayObtainStyledAttributes6.getFloat(ai1.SplitPlaceholderRule_splitRatio, 0.5f);
                                        int integer4 = typedArrayObtainStyledAttributes6.getInteger(ai1.SplitPlaceholderRule_splitMinWidthDp, 600);
                                        int integer5 = typedArrayObtainStyledAttributes6.getInteger(ai1.SplitPlaceholderRule_splitMinHeightDp, 600);
                                        int integer6 = typedArrayObtainStyledAttributes6.getInteger(ai1.SplitPlaceholderRule_splitMinSmallestWidthDp, 600);
                                        float f7 = typedArrayObtainStyledAttributes6.getFloat(ai1.SplitPlaceholderRule_splitMaxAspectRatioInPortrait, SplitRule.SPLIT_MAX_ASPECT_RATIO_PORTRAIT_DEFAULT.b);
                                        float f8 = typedArrayObtainStyledAttributes6.getFloat(ai1.SplitPlaceholderRule_splitMaxAspectRatioInLandscape, SplitRule.SPLIT_MAX_ASPECT_RATIO_LANDSCAPE_DEFAULT.b);
                                        context2 = applicationContext;
                                        int i11 = typedArrayObtainStyledAttributes6.getInt(ai1.SplitPlaceholderRule_splitLayoutDirection, SplitAttributes.LayoutDirection.LOCALE.b);
                                        int color4 = typedArrayObtainStyledAttributes6.getColor(ai1.SplitPlaceholderRule_animationBackgroundColor, 0);
                                        typedArrayObtainStyledAttributes6.recycle();
                                        SplitAttributes.Builder builder3 = new SplitAttributes.Builder();
                                        SplitAttributes.SplitType.Companion companion5 = SplitAttributes.SplitType.Companion;
                                        companion5.getClass();
                                        i2 = depth;
                                        SplitAttributes.SplitType splitTypeRatio2 = SplitAttributes.SplitType.SPLIT_TYPE_EXPAND;
                                        if (f6 != splitTypeRatio2.b) {
                                            splitTypeRatio2 = companion5.ratio(f6);
                                        }
                                        SplitAttributes.Builder splitType2 = builder3.setSplitType(splitTypeRatio2);
                                        SplitAttributes.LayoutDirection.Companion.getClass();
                                        SplitAttributes.Builder layoutDirection2 = splitType2.setLayoutDirection(SplitAttributes.LayoutDirection.Companion.a(i11));
                                        EmbeddingAnimationParams.Builder builder4 = new EmbeddingAnimationParams.Builder();
                                        EmbeddingAnimationBackground.Companion companion6 = EmbeddingAnimationBackground.Companion;
                                        companion6.getClass();
                                        SplitAttributes splitAttributesBuild2 = layoutDirection2.setAnimationParams(builder4.setAnimationBackground(Color.alpha(color4) != 255 ? EmbeddingAnimationBackground.DEFAULT : companion6.createColorBackground(color4)).build()).build();
                                        String packageName3 = context2.getApplicationContext().getPackageName();
                                        p pVar2 = p.INSTANCE;
                                        packageName3.getClass();
                                        pVar2.getClass();
                                        ComponentName componentNameB = p.b(packageName3, string9);
                                        b50 b50Var = b50.INSTANCE;
                                        Intent component = new Intent().setComponent(componentNameB);
                                        component.getClass();
                                        SplitPlaceholderRule.Builder minSmallestWidthDp2 = new SplitPlaceholderRule.Builder(b50Var, component).setTag(string8).setMinWidthDp(integer4).setMinHeightDp(integer5).setMinSmallestWidthDp(integer6);
                                        EmbeddingAspectRatio.Companion companion7 = EmbeddingAspectRatio.Companion;
                                        SplitPlaceholderRule.Builder sticky = minSmallestWidthDp2.setMaxAspectRatioInPortrait(companion7.a(f7)).setMaxAspectRatioInLandscape(companion7.a(f8)).setSticky(z3);
                                        SplitRule.FinishBehavior.Companion.getClass();
                                        splitPlaceholderRuleBuild = sticky.setFinishPrimaryWithPlaceholder(SplitRule.FinishBehavior.Companion.a(i10)).setDefaultSplitAttributes(splitAttributesBuild2).build();
                                        p.a(hashSet2, splitPlaceholderRuleBuild);
                                        splitPairRule = null;
                                        activityRule2 = null;
                                        splitPlaceholderRule = splitPlaceholderRuleBuild;
                                        break;
                                    }
                                default:
                                    context2 = applicationContext;
                                    i2 = depth;
                                    break;
                            }
                        } else {
                            context2 = applicationContext;
                            i2 = depth;
                        }
                        next = xml.next();
                    }
                    applicationContext = context2;
                    depth = i2;
                }
                hashSet = hashSet2;
            } catch (Resources.NotFoundException unused) {
                hashSet = null;
            }
            return hashSet == null ? b50.INSTANCE : hashSet;
        }

        private Companion() {
        }
    }
}
