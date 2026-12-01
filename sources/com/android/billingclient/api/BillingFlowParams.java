package com.android.billingclient.api;

import android.text.TextUtils;
import defpackage.cs;
import defpackage.hx2;
import defpackage.jj1;
import defpackage.nw2;
import defpackage.nz2;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class BillingFlowParams {
    public boolean a;
    public String b;
    public String c;
    public SubscriptionUpdateParams d;
    public hx2 e;
    public ArrayList f;
    public boolean g;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public String a;
        public String b;
        public ArrayList c;
        public ArrayList d;
        public boolean e;
        public SubscriptionUpdateParams.Builder f;

        private Builder() {
            SubscriptionUpdateParams.Builder builderNewBuilder = SubscriptionUpdateParams.newBuilder();
            builderNewBuilder.c = true;
            this.f = builderNewBuilder;
        }

        public BillingFlowParams build() {
            hx2 hx2VarL;
            ArrayList arrayList = this.d;
            boolean z = true;
            boolean z2 = (arrayList == null || arrayList.isEmpty()) ? false : true;
            ArrayList arrayList2 = this.c;
            boolean z3 = (arrayList2 == null || arrayList2.isEmpty()) ? false : true;
            if (!z2 && !z3) {
                jj1.h("Details of the products must be provided.");
                return null;
            }
            if (z2 && z3) {
                jj1.h("Set SkuDetails or ProductDetailsParams, not both.");
                return null;
            }
            if (!z2) {
                ArrayList arrayList3 = this.c;
                if (arrayList3 != null) {
                    int size = arrayList3.size();
                    int i = 0;
                    while (i < size) {
                        Object obj = arrayList3.get(i);
                        i++;
                        if (((ProductDetailsParams) obj) == null) {
                            jj1.h("ProductDetailsParams cannot be null.");
                            return null;
                        }
                    }
                }
            } else {
                if (this.d.contains(null)) {
                    jj1.h("SKU cannot be null.");
                    return null;
                }
                if (this.d.size() > 1) {
                    SkuDetails skuDetails = (SkuDetails) this.d.get(0);
                    String type = skuDetails.getType();
                    ArrayList arrayList4 = this.d;
                    int size2 = arrayList4.size();
                    for (int i2 = 0; i2 < size2; i2++) {
                        SkuDetails skuDetails2 = (SkuDetails) arrayList4.get(i2);
                        if (!type.equals("play_pass_subs") && !skuDetails2.getType().equals("play_pass_subs") && !type.equals(skuDetails2.getType())) {
                            jj1.h("SKUs should have the same type.");
                            return null;
                        }
                    }
                    String strZzd = skuDetails.zzd();
                    ArrayList arrayList5 = this.d;
                    int size3 = arrayList5.size();
                    for (int i3 = 0; i3 < size3; i3++) {
                        SkuDetails skuDetails3 = (SkuDetails) arrayList5.get(i3);
                        if (!type.equals("play_pass_subs") && !skuDetails3.getType().equals("play_pass_subs") && !strZzd.equals(skuDetails3.zzd())) {
                            jj1.h("All SKUs must have the same package name.");
                            return null;
                        }
                    }
                }
            }
            BillingFlowParams billingFlowParams = new BillingFlowParams();
            if ((!z2 || ((SkuDetails) this.d.get(0)).zzd().isEmpty()) && (!z3 || ((ProductDetailsParams) this.c.get(0)).zza().zza().isEmpty())) {
                z = false;
            }
            billingFlowParams.a = z;
            billingFlowParams.b = this.a;
            billingFlowParams.c = this.b;
            billingFlowParams.d = this.f.build();
            ArrayList arrayList6 = this.d;
            billingFlowParams.f = arrayList6 != null ? new ArrayList(arrayList6) : new ArrayList();
            billingFlowParams.g = this.e;
            ArrayList arrayList7 = this.c;
            if (arrayList7 != null) {
                hx2VarL = hx2.l(arrayList7);
            } else {
                nw2 nw2Var = hx2.b;
                hx2VarL = nz2.e;
            }
            billingFlowParams.e = hx2VarL;
            return billingFlowParams;
        }

        public Builder setIsOfferPersonalized(boolean z) {
            this.e = z;
            return this;
        }

        public Builder setObfuscatedAccountId(String str) {
            this.a = str;
            return this;
        }

        public Builder setObfuscatedProfileId(String str) {
            this.b = str;
            return this;
        }

        public Builder setProductDetailsParamsList(List<ProductDetailsParams> list) {
            this.c = new ArrayList(list);
            return this;
        }

        @Deprecated
        public Builder setSkuDetails(SkuDetails skuDetails) {
            ArrayList arrayList = new ArrayList();
            arrayList.add(skuDetails);
            this.d = arrayList;
            return this;
        }

        public Builder setSubscriptionUpdateParams(SubscriptionUpdateParams subscriptionUpdateParams) {
            SubscriptionUpdateParams.Builder builderNewBuilder = SubscriptionUpdateParams.newBuilder();
            builderNewBuilder.zzb(subscriptionUpdateParams.a);
            builderNewBuilder.setSubscriptionReplacementMode(subscriptionUpdateParams.c);
            builderNewBuilder.setOriginalExternalTransactionId(subscriptionUpdateParams.b);
            this.f = builderNewBuilder;
            return this;
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class SubscriptionUpdateParams {
        public String a;
        public String b;
        public int c = 0;

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static class Builder {
            public String a;
            public String b;
            public boolean c;
            public int d = 0;

            private Builder() {
            }

            public SubscriptionUpdateParams build() {
                boolean z = true;
                if (TextUtils.isEmpty(this.a) && TextUtils.isEmpty(null)) {
                    z = false;
                }
                boolean zIsEmpty = TextUtils.isEmpty(this.b);
                if (z && !zIsEmpty) {
                    jj1.h("Please provide Old SKU purchase information(token/id) or original external transaction id, not both.");
                    return null;
                }
                if (!this.c && !z && zIsEmpty) {
                    jj1.h("Old SKU purchase information(token/id) or original external transaction id must be provided.");
                    return null;
                }
                SubscriptionUpdateParams subscriptionUpdateParams = new SubscriptionUpdateParams();
                subscriptionUpdateParams.a = this.a;
                subscriptionUpdateParams.c = this.d;
                subscriptionUpdateParams.b = this.b;
                return subscriptionUpdateParams;
            }

            public Builder setOldPurchaseToken(String str) {
                this.a = str;
                return this;
            }

            public Builder setOriginalExternalTransactionId(String str) {
                this.b = str;
                return this;
            }

            @Deprecated
            public Builder setSubscriptionReplacementMode(int i) {
                this.d = i;
                return this;
            }

            @Deprecated
            public final Builder zzb(String str) {
                this.a = str;
                return this;
            }
        }

        private SubscriptionUpdateParams() {
        }

        public static Builder newBuilder() {
            Builder builder = new Builder();
            builder.d = 0;
            return builder;
        }
    }

    private BillingFlowParams() {
        throw null;
    }

    public static Builder newBuilder() {
        Builder builder = new Builder();
        SubscriptionUpdateParams.Builder builderNewBuilder = SubscriptionUpdateParams.newBuilder();
        builderNewBuilder.c = true;
        builder.f = builderNewBuilder;
        return builder;
    }

    public int zza() {
        return 0;
    }

    public final int zzb() {
        return this.d.c;
    }

    public long zzc() {
        return 0L;
    }

    public final String zze() {
        return this.b;
    }

    public final String zzf() {
        return this.c;
    }

    public String zzg() {
        return null;
    }

    public final String zzh() {
        return this.d.a;
    }

    public final String zzi() {
        return this.d.b;
    }

    public final ArrayList zzj() {
        ArrayList arrayList = new ArrayList();
        arrayList.addAll(this.f);
        return arrayList;
    }

    public final List zzk() {
        return this.e;
    }

    public final boolean zzs() {
        return this.g;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class ProductDetailsParams {
        public final SubscriptionProductReplacementParams a;
        public final ProductDetails b;
        public final String c;

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static class Builder {
            public SubscriptionProductReplacementParams a;
            public ProductDetails b;
            public String c;

            private Builder() {
                throw null;
            }

            public ProductDetailsParams build() {
                if (this.b != null) {
                    return new ProductDetailsParams(this);
                }
                cs.h("ProductDetails is required for constructing ProductDetailsParams.");
                return null;
            }

            public Builder setOfferToken(String str) {
                if (TextUtils.isEmpty(str)) {
                    jj1.h("offerToken can not be empty");
                    return null;
                }
                this.c = str;
                return this;
            }

            public Builder setProductDetails(ProductDetails productDetails) {
                this.b = productDetails;
                if (productDetails.getOneTimePurchaseOfferDetails() != null) {
                    productDetails.getOneTimePurchaseOfferDetails().getClass();
                    ProductDetails.OneTimePurchaseOfferDetails oneTimePurchaseOfferDetails = productDetails.getOneTimePurchaseOfferDetails();
                    if (oneTimePurchaseOfferDetails.getOfferToken() != null) {
                        this.c = oneTimePurchaseOfferDetails.getOfferToken();
                    }
                }
                return this;
            }

            public Builder setSubscriptionProductReplacementParams(SubscriptionProductReplacementParams subscriptionProductReplacementParams) {
                this.a = subscriptionProductReplacementParams;
                return this;
            }
        }

        public /* synthetic */ ProductDetailsParams(Builder builder) {
            this.b = builder.b;
            this.c = builder.c;
            this.a = builder.a;
        }

        public static Builder newBuilder() {
            return new Builder();
        }

        public SubscriptionProductReplacementParams getSubscriptionProductReplacementParams() {
            return this.a;
        }

        public final ProductDetails zza() {
            return this.b;
        }

        public final String zzb() {
            return this.c;
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static class SubscriptionProductReplacementParams {
            public String a;
            public int b;

            public static Builder newBuilder() {
                return new Builder(0);
            }

            public String getOldProductId() {
                return this.a;
            }

            public int getReplacementMode() {
                return this.b;
            }

            /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
            public static class Builder {
                public String a;
                public int b;

                private Builder() {
                    this.b = 0;
                }

                public SubscriptionProductReplacementParams build() {
                    SubscriptionProductReplacementParams subscriptionProductReplacementParams = new SubscriptionProductReplacementParams();
                    subscriptionProductReplacementParams.a = this.a;
                    subscriptionProductReplacementParams.b = this.b;
                    return subscriptionProductReplacementParams;
                }

                public Builder setOldProductId(String str) {
                    this.a = str;
                    return this;
                }

                public Builder setReplacementMode(int i) {
                    this.b = i;
                    return this;
                }

                public /* synthetic */ Builder(int i) {
                    this();
                }
            }
        }
    }
}
