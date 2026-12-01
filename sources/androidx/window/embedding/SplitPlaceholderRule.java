package androidx.window.embedding;

import android.content.Intent;
import defpackage.im0;
import defpackage.nc1;
import defpackage.uo;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SplitPlaceholderRule extends SplitRule {
    public final Set h;
    public final Intent i;
    public final boolean j;
    public final SplitRule.FinishBehavior k;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public SplitPlaceholderRule(String str, Set set, Intent intent, boolean z, SplitRule.FinishBehavior finishBehavior, int i, int i2, int i3, EmbeddingAspectRatio embeddingAspectRatio, EmbeddingAspectRatio embeddingAspectRatio2, SplitAttributes splitAttributes) {
        super(str, i, i2, i3, embeddingAspectRatio, embeddingAspectRatio2, splitAttributes);
        set.getClass();
        intent.getClass();
        finishBehavior.getClass();
        embeddingAspectRatio.getClass();
        embeddingAspectRatio2.getClass();
        splitAttributes.getClass();
        nc1.b(!(finishBehavior == SplitRule.FinishBehavior.NEVER), "NEVER is not a valid configuration for SplitPlaceholderRule. Please use FINISH_ALWAYS or FINISH_ADJACENT instead or refer to the current API.", new Object[0]);
        this.h = uo.a0(set);
        this.i = intent;
        this.j = z;
        this.k = finishBehavior;
    }

    @Override // androidx.window.embedding.SplitRule, androidx.window.embedding.EmbeddingRule
    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof SplitPlaceholderRule) || !super.equals(obj)) {
            return false;
        }
        SplitPlaceholderRule splitPlaceholderRule = (SplitPlaceholderRule) obj;
        return im0.c(this.i, splitPlaceholderRule.i) && this.j == splitPlaceholderRule.j && im0.c(this.k, splitPlaceholderRule.k) && im0.c(this.h, splitPlaceholderRule.h);
    }

    public final Set<ActivityFilter> getFilters() {
        return this.h;
    }

    public final SplitRule.FinishBehavior getFinishPrimaryWithPlaceholder() {
        return this.k;
    }

    public final Intent getPlaceholderIntent() {
        return this.i;
    }

    @Override // androidx.window.embedding.SplitRule, androidx.window.embedding.EmbeddingRule
    public final int hashCode() {
        return this.h.hashCode() + ((this.k.hashCode() + ((((this.i.hashCode() + (super.hashCode() * 31)) * 31) + (this.j ? 1231 : 1237)) * 31)) * 31);
    }

    public final boolean isSticky() {
        return this.j;
    }

    @Override // androidx.window.embedding.SplitRule
    public final String toString() {
        return "SplitPlaceholderRule{tag=" + getTag() + ", defaultSplitAttributes=" + getDefaultSplitAttributes() + ", minWidthDp=" + getMinWidthDp() + ", minHeightDp=" + getMinHeightDp() + ", minSmallestWidthDp=" + getMinSmallestWidthDp() + ", maxAspectRatioInPortrait=" + getMaxAspectRatioInPortrait() + ", maxAspectRatioInLandscape=" + getMaxAspectRatioInLandscape() + ", placeholderIntent=" + this.i + ", isSticky=" + this.j + ", finishPrimaryWithPlaceholder=" + this.k + ", filters=" + this.h + '}';
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public final Set a;
        public final Intent b;
        public String c;
        public int d;
        public int e;
        public int f;
        public EmbeddingAspectRatio g;
        public EmbeddingAspectRatio h;
        public SplitRule.FinishBehavior i;
        public boolean j;
        public SplitAttributes k;

        /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
        public Builder(SplitPlaceholderRule splitPlaceholderRule) {
            this(splitPlaceholderRule.getFilters(), splitPlaceholderRule.getPlaceholderIntent());
            splitPlaceholderRule.getClass();
            setTag(splitPlaceholderRule.getTag()).setMinWidthDp(splitPlaceholderRule.getMinWidthDp()).setMinHeightDp(splitPlaceholderRule.getMinHeightDp()).setMinSmallestWidthDp(splitPlaceholderRule.getMinSmallestWidthDp()).setMaxAspectRatioInPortrait(splitPlaceholderRule.getMaxAspectRatioInPortrait()).setMaxAspectRatioInLandscape(splitPlaceholderRule.getMaxAspectRatioInLandscape()).setFinishPrimaryWithPlaceholder(splitPlaceholderRule.getFinishPrimaryWithPlaceholder()).setSticky(splitPlaceholderRule.isSticky()).setDefaultSplitAttributes(splitPlaceholderRule.getDefaultSplitAttributes());
        }

        public final SplitPlaceholderRule build() {
            return new SplitPlaceholderRule(this.c, this.a, this.b, this.j, this.i, this.d, this.e, this.f, this.g, this.h, this.k);
        }

        public final Builder setDefaultSplitAttributes(SplitAttributes splitAttributes) {
            splitAttributes.getClass();
            this.k = splitAttributes;
            return this;
        }

        public final Builder setFinishPrimaryWithPlaceholder(SplitRule.FinishBehavior finishBehavior) {
            finishBehavior.getClass();
            this.i = finishBehavior;
            return this;
        }

        public final Builder setMaxAspectRatioInLandscape(EmbeddingAspectRatio embeddingAspectRatio) {
            embeddingAspectRatio.getClass();
            this.h = embeddingAspectRatio;
            return this;
        }

        public final Builder setMaxAspectRatioInPortrait(EmbeddingAspectRatio embeddingAspectRatio) {
            embeddingAspectRatio.getClass();
            this.g = embeddingAspectRatio;
            return this;
        }

        public final Builder setMinHeightDp(int i) {
            this.e = i;
            return this;
        }

        public final Builder setMinSmallestWidthDp(int i) {
            this.f = i;
            return this;
        }

        public final Builder setMinWidthDp(int i) {
            this.d = i;
            return this;
        }

        public final Builder setSticky(boolean z) {
            this.j = z;
            return this;
        }

        public final Builder setTag(String str) {
            this.c = str;
            return this;
        }

        public Builder(Set<ActivityFilter> set, Intent intent) {
            set.getClass();
            intent.getClass();
            this.a = set;
            this.b = intent;
            this.d = 600;
            this.e = 600;
            this.f = 600;
            this.g = SplitRule.SPLIT_MAX_ASPECT_RATIO_PORTRAIT_DEFAULT;
            this.h = SplitRule.SPLIT_MAX_ASPECT_RATIO_LANDSCAPE_DEFAULT;
            this.i = SplitRule.FinishBehavior.ALWAYS;
            this.k = new SplitAttributes.Builder().build();
        }
    }
}
