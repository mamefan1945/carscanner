package androidx.sqlite;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface SQLiteStatement extends AutoCloseable {
    /* JADX INFO: renamed from: bindBlob */
    void mo6bindBlob(int i, byte[] bArr);

    /* JADX INFO: renamed from: bindDouble */
    void mo7bindDouble(int i, double d);

    /* JADX INFO: renamed from: bindLong */
    void mo8bindLong(int i, long j);

    /* JADX INFO: renamed from: bindNull */
    void mo9bindNull(int i);

    /* JADX INFO: renamed from: bindText */
    void mo10bindText(int i, String str);

    /* JADX INFO: renamed from: clearBindings */
    void mo11clearBindings();

    byte[] getBlob(int i);

    int getColumnCount();

    String getColumnName(int i);

    long getLong(int i);

    String getText(int i);

    boolean isNull(int i);

    void reset();

    boolean s();

    boolean step();
}
