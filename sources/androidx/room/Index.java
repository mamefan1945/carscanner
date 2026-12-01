package androidx.room;

import defpackage.g60;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;
import java.lang.annotation.Target;
import kotlin.enums.EnumEntries;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Target({})
@Retention(RetentionPolicy.CLASS)
public @interface Index {

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Order {
        public static final Order ASC;
        public static final Order DESC;
        public static final /* synthetic */ Order[] a;
        public static final /* synthetic */ g60 b;

        static {
            Order order = new Order("ASC", 0);
            ASC = order;
            Order order2 = new Order("DESC", 1);
            DESC = order2;
            Order[] orderArr = {order, order2};
            a = orderArr;
            b = new g60(orderArr);
        }

        public static EnumEntries<Order> getEntries() {
            return b;
        }

        public static Order valueOf(String str) {
            return (Order) Enum.valueOf(Order.class, str);
        }

        public static Order[] values() {
            return (Order[]) a.clone();
        }
    }
}
