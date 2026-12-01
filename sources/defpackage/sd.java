package defpackage;

import com.google.android.datatransport.ProductData;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sd extends ProductData {
    public final Integer a;

    public sd(Integer num) {
        this.a = num;
    }

    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if (!(obj instanceof ProductData)) {
            return false;
        }
        ProductData productData = (ProductData) obj;
        Integer num = this.a;
        if (num == null) {
            return productData.getProductId() == null;
        }
        return num.equals(productData.getProductId());
    }

    @Override // com.google.android.datatransport.ProductData
    public final Integer getProductId() {
        return this.a;
    }

    public final int hashCode() {
        Integer num = this.a;
        return (num == null ? 0 : num.hashCode()) ^ 1000003;
    }

    public final String toString() {
        return "ProductData{productId=" + this.a + "}";
    }
}
