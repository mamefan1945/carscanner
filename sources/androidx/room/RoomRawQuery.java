package androidx.room;

import androidx.sqlite.SQLiteStatement;
import defpackage.qw;
import defpackage.v2;
import defpackage.w82;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class RoomRawQuery {
    public final String a;
    public final defpackage.i b;

    public RoomRawQuery(String str, Function1<? super SQLiteStatement, w82> function1) {
        str.getClass();
        function1.getClass();
        this.a = str;
        this.b = new defpackage.i(function1, (byte) 11);
    }

    public final Function1<SQLiteStatement, w82> getBindingFunction() {
        return this.b;
    }

    public final String getSql() {
        return this.a;
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public RoomRawQuery(String str) {
        this(str, null, 2, 0 == true ? 1 : 0);
        str.getClass();
    }

    public /* synthetic */ RoomRawQuery(String str, Function1 function1, int i, qw qwVar) {
        this(str, (i & 2) != 0 ? new v2((byte) 29) : function1);
    }
}
