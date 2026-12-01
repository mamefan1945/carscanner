package defpackage;

import androidx.sqlite.SQLiteConnection;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecDao_Impl;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class kh2 implements Function1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ WorkSpecDao_Impl b;
    public final /* synthetic */ WorkSpec c;

    public /* synthetic */ kh2(WorkSpecDao_Impl workSpecDao_Impl, WorkSpec workSpec, byte b) {
        this.a = b;
        this.b = workSpecDao_Impl;
        this.c = workSpec;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) throws Exception {
        byte b = this.a;
        WorkSpec workSpec = this.c;
        WorkSpecDao_Impl workSpecDao_Impl = this.b;
        SQLiteConnection sQLiteConnection = (SQLiteConnection) obj;
        switch (b) {
            case 0:
                WorkSpecDao_Impl.Companion companion = WorkSpecDao_Impl.Companion;
                sQLiteConnection.getClass();
                workSpecDao_Impl.c.handle(sQLiteConnection, workSpec);
                break;
            default:
                WorkSpecDao_Impl.Companion companion2 = WorkSpecDao_Impl.Companion;
                sQLiteConnection.getClass();
                workSpecDao_Impl.b.insert(sQLiteConnection, workSpec);
                break;
        }
        return w82.INSTANCE;
    }
}
