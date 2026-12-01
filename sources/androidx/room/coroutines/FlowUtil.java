package androidx.room.coroutines;

import androidx.room.RoomDatabase;
import androidx.sqlite.SQLiteConnection;
import defpackage.bb0;
import defpackage.ka0;
import java.util.Arrays;
import kotlin.jvm.functions.Function1;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class FlowUtil {
    public static final <R> Flow<R> createFlow(RoomDatabase roomDatabase, boolean z, String[] strArr, Function1<? super SQLiteConnection, ? extends R> function1) {
        roomDatabase.getClass();
        strArr.getClass();
        function1.getClass();
        return new bb0(ka0.a(roomDatabase.getInvalidationTracker().createFlow((String[]) Arrays.copyOf(strArr, strArr.length), true)), roomDatabase, z, function1);
    }
}
