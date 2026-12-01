package defpackage;

import androidx.room.util.SQLiteConnectionUtil;
import androidx.sqlite.SQLiteConnection;
import androidx.sqlite.SQLiteStatement;
import androidx.work.impl.model.WorkSpecDao_Impl;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class nh2 implements Function1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ long b;
    public final /* synthetic */ String c;

    public /* synthetic */ nh2(long j, String str, byte b) {
        this.a = b;
        this.b = j;
        this.c = str;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) throws Exception {
        byte b = this.a;
        String str = this.c;
        long j = this.b;
        SQLiteConnection sQLiteConnection = (SQLiteConnection) obj;
        WorkSpecDao_Impl.Companion companion = WorkSpecDao_Impl.Companion;
        switch (b) {
            case 0:
                sQLiteConnection.getClass();
                SQLiteStatement sQLiteStatementPrepare = sQLiteConnection.prepare("UPDATE workspec SET next_schedule_time_override=? WHERE id=?");
                try {
                    sQLiteStatementPrepare.mo8bindLong(1, j);
                    sQLiteStatementPrepare.mo10bindText(2, str);
                    sQLiteStatementPrepare.step();
                    return w82.INSTANCE;
                } finally {
                    sQLiteStatementPrepare.close();
                }
            case 1:
                sQLiteConnection.getClass();
                SQLiteStatement sQLiteStatementPrepare2 = sQLiteConnection.prepare("UPDATE workspec SET schedule_requested_at=? WHERE id=?");
                try {
                    sQLiteStatementPrepare2.mo8bindLong(1, j);
                    sQLiteStatementPrepare2.mo10bindText(2, str);
                    sQLiteStatementPrepare2.step();
                    return Integer.valueOf(SQLiteConnectionUtil.getTotalChangedRows(sQLiteConnection));
                } finally {
                    sQLiteStatementPrepare2.close();
                }
            default:
                sQLiteConnection.getClass();
                SQLiteStatement sQLiteStatementPrepare3 = sQLiteConnection.prepare("UPDATE workspec SET last_enqueue_time=? WHERE id=?");
                try {
                    sQLiteStatementPrepare3.mo8bindLong(1, j);
                    sQLiteStatementPrepare3.mo10bindText(2, str);
                    sQLiteStatementPrepare3.step();
                    return w82.INSTANCE;
                } finally {
                    sQLiteStatementPrepare3.close();
                }
        }
    }
}
