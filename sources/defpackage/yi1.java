package defpackage;

import androidx.sqlite.SQLiteConnection;
import androidx.work.impl.model.RawWorkInfoDao_Impl;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class yi1 implements Function1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ RawWorkInfoDao_Impl b;
    public final /* synthetic */ SQLiteConnection c;

    public /* synthetic */ yi1(RawWorkInfoDao_Impl rawWorkInfoDao_Impl, SQLiteConnection sQLiteConnection, byte b) {
        this.a = b;
        this.b = rawWorkInfoDao_Impl;
        this.c = sQLiteConnection;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) {
        byte b = this.a;
        SQLiteConnection sQLiteConnection = this.c;
        RawWorkInfoDao_Impl rawWorkInfoDao_Impl = this.b;
        ib ibVar = (ib) obj;
        switch (b) {
            case 0:
                RawWorkInfoDao_Impl.Companion companion = RawWorkInfoDao_Impl.Companion;
                ibVar.getClass();
                rawWorkInfoDao_Impl.a(sQLiteConnection, ibVar);
                break;
            default:
                RawWorkInfoDao_Impl.Companion companion2 = RawWorkInfoDao_Impl.Companion;
                ibVar.getClass();
                rawWorkInfoDao_Impl.b(sQLiteConnection, ibVar);
                break;
        }
        return w82.INSTANCE;
    }
}
