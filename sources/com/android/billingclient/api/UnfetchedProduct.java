package com.android.billingclient.api;

import android.text.TextUtils;
import defpackage.b2;
import defpackage.jj1;
import org.json.JSONObject;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class UnfetchedProduct {
    public final String a;
    public final String b;
    public final String c;
    public final int d;
    public final String e;

    public UnfetchedProduct(String str) {
        this.a = str;
        JSONObject jSONObject = new JSONObject(str);
        this.b = jSONObject.optString("productId");
        String strOptString = jSONObject.optString("type");
        this.c = strOptString;
        this.d = jSONObject.has("statusCode") ? jSONObject.optInt("statusCode") : 0;
        if (TextUtils.isEmpty(strOptString)) {
            jj1.h("Product type cannot be empty.");
            throw null;
        }
        this.e = jSONObject.optString("serializedDocid");
    }

    public static UnfetchedProduct fromJson(String str) {
        return new UnfetchedProduct(str);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj instanceof UnfetchedProduct) {
            return TextUtils.equals(this.a, ((UnfetchedProduct) obj).a);
        }
        return false;
    }

    public String getProductId() {
        return this.b;
    }

    public String getProductType() {
        return this.c;
    }

    public String getSerializedDocid() {
        return this.e;
    }

    public int getStatusCode() {
        return this.d;
    }

    public final int hashCode() {
        return this.a.hashCode();
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("UnfetchedProduct{productId='");
        sb.append(this.b);
        sb.append("', productType='");
        sb.append(this.c);
        sb.append("', statusCode=");
        return b2.r(sb, "}", this.d);
    }
}
