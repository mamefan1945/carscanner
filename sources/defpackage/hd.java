package defpackage;

import com.google.android.datatransport.Event;
import com.google.android.datatransport.EventContext;
import com.google.android.datatransport.Priority;
import com.google.android.datatransport.ProductData;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hd extends Event {
    public final Integer a;
    public final Object b;
    public final Priority c;
    public final ProductData d;
    public final EventContext e;

    public hd(Integer num, Object obj, Priority priority, ProductData productData, EventContext eventContext) {
        this.a = num;
        if (obj == null) {
            cs.h("Null payload");
            throw null;
        }
        this.b = obj;
        if (priority == null) {
            cs.h("Null priority");
            throw null;
        }
        this.c = priority;
        this.d = productData;
        this.e = eventContext;
    }

    public final boolean equals(Object obj) {
        ProductData productData;
        EventContext eventContext;
        if (obj == this) {
            return true;
        }
        if (obj instanceof Event) {
            Event event = (Event) obj;
            Integer num = this.a;
            if (num != null ? num.equals(event.getCode()) : event.getCode() == null) {
                if (this.b.equals(event.getPayload()) && this.c.equals(event.getPriority()) && ((productData = this.d) != null ? productData.equals(event.getProductData()) : event.getProductData() == null) && ((eventContext = this.e) != null ? eventContext.equals(event.getEventContext()) : event.getEventContext() == null)) {
                    return true;
                }
            }
        }
        return false;
    }

    @Override // com.google.android.datatransport.Event
    public final Integer getCode() {
        return this.a;
    }

    @Override // com.google.android.datatransport.Event
    public final EventContext getEventContext() {
        return this.e;
    }

    @Override // com.google.android.datatransport.Event
    public final Object getPayload() {
        return this.b;
    }

    @Override // com.google.android.datatransport.Event
    public final Priority getPriority() {
        return this.c;
    }

    @Override // com.google.android.datatransport.Event
    public final ProductData getProductData() {
        return this.d;
    }

    public final int hashCode() {
        Integer num = this.a;
        int iHashCode = ((((((num == null ? 0 : num.hashCode()) ^ 1000003) * 1000003) ^ this.b.hashCode()) * 1000003) ^ this.c.hashCode()) * 1000003;
        ProductData productData = this.d;
        int iHashCode2 = (iHashCode ^ (productData == null ? 0 : productData.hashCode())) * 1000003;
        EventContext eventContext = this.e;
        return iHashCode2 ^ (eventContext != null ? eventContext.hashCode() : 0);
    }

    public final String toString() {
        return "Event{code=" + this.a + ", payload=" + this.b + ", priority=" + this.c + ", productData=" + this.d + ", eventContext=" + this.e + "}";
    }
}
