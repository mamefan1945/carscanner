package defpackage;

import androidx.work.Logger;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class qg2 {
    public static final String WORK_DATABASE_NAME = "androidx.work.workdb";
    public static final String a;
    public static final String[] b;

    static {
        String strTagWithPrefix = Logger.tagWithPrefix("WrkDbPathHelper");
        strTagWithPrefix.getClass();
        a = strTagWithPrefix;
        b = new String[]{"-journal", "-shm", "-wal"};
    }
}
