package com.android.billingclient.api;

import java.util.ArrayList;
import java.util.Collections;
import java.util.HashSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class InAppMessageParams {
    public final ArrayList a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public final HashSet a = new HashSet();

        public Builder addAllInAppMessageCategoriesToShow() {
            this.a.add(2);
            return this;
        }

        public Builder addInAppMessageCategoryToShow(int i) {
            this.a.add(Integer.valueOf(i));
            return this;
        }

        public InAppMessageParams build() {
            return new InAppMessageParams(this.a);
        }
    }

    public /* synthetic */ InAppMessageParams(HashSet hashSet) {
        this.a = new ArrayList(Collections.unmodifiableList(new ArrayList(hashSet)));
    }

    public static Builder newBuilder() {
        return new Builder();
    }
}
