package defpackage;

import androidx.room.RoomDatabase;
import androidx.room.RoomDatabaseKt;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class im1 extends ss {
    public RoomDatabase d;
    public Function2 e;
    public /* synthetic */ Object f;
    public int g;

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.f = obj;
        this.g |= Integer.MIN_VALUE;
        return RoomDatabaseKt.useWriterConnection(null, null, this);
    }
}
