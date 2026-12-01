package com.android.billingclient.api;

import defpackage.hx2;
import defpackage.jj1;
import java.util.HashSet;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class QueryProductDetailsParams {
    public final hx2 a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public hx2 a;

        private Builder() {
            throw null;
        }

        public QueryProductDetailsParams build() {
            if (this.a != null) {
                return new QueryProductDetailsParams(this);
            }
            jj1.h("Product list must be set to a non empty list.");
            return null;
        }

        public Builder setProductList(List<Product> list) {
            if (list == null || list.isEmpty()) {
                jj1.h("Product list cannot be empty.");
                return null;
            }
            HashSet hashSet = new HashSet();
            for (Product product : list) {
                if (!"play_pass_subs".equals(product.zzb())) {
                    hashSet.add(product.zzb());
                }
            }
            if (hashSet.size() <= 1) {
                this.a = hx2.l(list);
                return this;
            }
            jj1.h("All products should be of the same product type.");
            return null;
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Product {
        public final String a;
        public final String b;

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static class Builder {
            public String a;
            public String b;

            private Builder() {
                throw null;
            }

            public Product build() {
                String str = this.b;
                if ("first_party".equals(str)) {
                    jj1.h("Serialized doc id must be provided for first party products.");
                    return null;
                }
                if (this.a == null) {
                    jj1.h("Product id must be provided.");
                    return null;
                }
                if (str != null) {
                    return new Product(this);
                }
                jj1.h("Product type must be provided.");
                return null;
            }

            public Builder setProductId(String str) {
                this.a = str;
                return this;
            }

            public Builder setProductType(String str) {
                this.b = str;
                return this;
            }
        }

        public /* synthetic */ Product(Builder builder) {
            this.a = builder.a;
            this.b = builder.b;
        }

        public static Builder newBuilder() {
            return new Builder();
        }

        public final String zza() {
            return this.a;
        }

        public final String zzb() {
            return this.b;
        }
    }

    public /* synthetic */ QueryProductDetailsParams(Builder builder) {
        this.a = builder.a;
    }

    public static Builder newBuilder() {
        return new Builder();
    }

    public final String zzb() {
        return ((Product) this.a.get(0)).zzb();
    }
}
