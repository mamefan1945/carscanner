package com.android.billingclient.api;

import defpackage.jj1;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Deprecated
public class SkuDetailsParams {
    public String a;
    public ArrayList b;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public String a;
        public ArrayList b;

        private Builder() {
            throw null;
        }

        public SkuDetailsParams build() {
            String str = this.a;
            if (str == null) {
                jj1.h("SKU type must be set");
                return null;
            }
            if (this.b == null) {
                jj1.h("SKU list must be set");
                return null;
            }
            SkuDetailsParams skuDetailsParams = new SkuDetailsParams();
            skuDetailsParams.a = str;
            skuDetailsParams.b = this.b;
            return skuDetailsParams;
        }

        public Builder setSkusList(List<String> list) {
            this.b = new ArrayList(list);
            return this;
        }

        public Builder setType(String str) {
            this.a = str;
            return this;
        }
    }

    public static Builder newBuilder() {
        return new Builder();
    }

    public String getSkuType() {
        return this.a;
    }

    public List<String> getSkusList() {
        return this.b;
    }
}
