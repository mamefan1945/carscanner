package androidx.work;

import defpackage.g60;
import kotlin.enums.EnumEntries;

/* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
/* JADX WARN: Unknown enum class pattern. Please report as an issue! */
/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class NetworkType {
    public static final NetworkType CONNECTED;
    public static final NetworkType METERED;
    public static final NetworkType NOT_REQUIRED;
    public static final NetworkType NOT_ROAMING;
    public static final NetworkType TEMPORARILY_UNMETERED;
    public static final NetworkType UNMETERED;
    public static final /* synthetic */ NetworkType[] a;
    public static final /* synthetic */ g60 b;

    static {
        NetworkType networkType = new NetworkType("NOT_REQUIRED", 0);
        NOT_REQUIRED = networkType;
        NetworkType networkType2 = new NetworkType("CONNECTED", 1);
        CONNECTED = networkType2;
        NetworkType networkType3 = new NetworkType("UNMETERED", 2);
        UNMETERED = networkType3;
        NetworkType networkType4 = new NetworkType("NOT_ROAMING", 3);
        NOT_ROAMING = networkType4;
        NetworkType networkType5 = new NetworkType("METERED", 4);
        METERED = networkType5;
        NetworkType networkType6 = new NetworkType("TEMPORARILY_UNMETERED", 5);
        TEMPORARILY_UNMETERED = networkType6;
        NetworkType[] networkTypeArr = {networkType, networkType2, networkType3, networkType4, networkType5, networkType6};
        a = networkTypeArr;
        b = new g60(networkTypeArr);
    }

    public static EnumEntries<NetworkType> getEntries() {
        return b;
    }

    public static NetworkType valueOf(String str) {
        return (NetworkType) Enum.valueOf(NetworkType.class, str);
    }

    public static NetworkType[] values() {
        return (NetworkType[]) a.clone();
    }
}
