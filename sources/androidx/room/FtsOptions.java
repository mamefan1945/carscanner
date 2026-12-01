package androidx.room;

import defpackage.g60;
import kotlin.enums.EnumEntries;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class FtsOptions {
    public static final FtsOptions INSTANCE = new FtsOptions();
    public static final String TOKENIZER_ICU = "icu";
    public static final String TOKENIZER_PORTER = "porter";
    public static final String TOKENIZER_SIMPLE = "simple";
    public static final String TOKENIZER_UNICODE61 = "unicode61";

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class MatchInfo {
        public static final MatchInfo FTS3;
        public static final MatchInfo FTS4;
        public static final /* synthetic */ MatchInfo[] a;
        public static final /* synthetic */ g60 b;

        static {
            MatchInfo matchInfo = new MatchInfo("FTS3", 0);
            FTS3 = matchInfo;
            MatchInfo matchInfo2 = new MatchInfo("FTS4", 1);
            FTS4 = matchInfo2;
            MatchInfo[] matchInfoArr = {matchInfo, matchInfo2};
            a = matchInfoArr;
            b = new g60(matchInfoArr);
        }

        public static EnumEntries<MatchInfo> getEntries() {
            return b;
        }

        public static MatchInfo valueOf(String str) {
            return (MatchInfo) Enum.valueOf(MatchInfo.class, str);
        }

        public static MatchInfo[] values() {
            return (MatchInfo[]) a.clone();
        }
    }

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

    private FtsOptions() {
    }
}
