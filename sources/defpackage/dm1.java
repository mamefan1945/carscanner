package defpackage;

import androidx.room.RoomDatabase;
import androidx.room.RoomDatabaseKt;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class dm1 extends of0 implements Function2 {
    public final /* synthetic */ byte g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ dm1(int i, Object obj, Class cls, String str, String str2, int i2, byte b) {
        super(i, obj, cls, str, str2, i2);
        this.g = b;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        switch (this.g) {
            case 0:
                return RoomDatabaseKt.compatTransactionCoroutineExecute((RoomDatabase) this.receiver, (Function1) obj, (Continuation) obj2);
            default:
                return RoomDatabaseKt.compatTransactionCoroutineExecute((RoomDatabase) this.receiver, (Function1) obj, (Continuation) obj2);
        }
    }
}
