package androidx.window.embedding;

import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ActivityRule extends EmbeddingRule {
    public final Set b;
    public final boolean c;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public final Set a;
        public String b;
        public boolean c;

        public Builder(Set<ActivityFilter> set) {
            set.getClass();
            this.a = set;
        }

        public final ActivityRule build() {
            return new ActivityRule(this.b, this.a, this.c);
        }

        public final Builder setAlwaysExpand(boolean z) {
            this.c = z;
            return this;
        }

        public final Builder setTag(String str) {
            this.b = str;
            return this;
        }
    }

    public ActivityRule(String str, Set set, boolean z) {
        super(str);
        this.b = set;
        this.c = z;
    }

    @Override // androidx.window.embedding.EmbeddingRule
    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof ActivityRule) || !super.equals(obj)) {
            return false;
        }
        ActivityRule activityRule = (ActivityRule) obj;
        return this.b.equals(activityRule.b) && this.c == activityRule.c;
    }

    public final boolean getAlwaysExpand() {
        return this.c;
    }

    public final Set<ActivityFilter> getFilters() {
        return this.b;
    }

    @Override // androidx.window.embedding.EmbeddingRule
    public final int hashCode() {
        return ((this.b.hashCode() + (super.hashCode() * 31)) * 31) + (this.c ? 1231 : 1237);
    }

    public final String toString() {
        return "ActivityRule:{tag={" + getTag() + "},filters={" + this.b + "}, alwaysExpand={" + this.c + "}}";
    }
}
